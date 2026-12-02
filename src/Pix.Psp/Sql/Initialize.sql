SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lock int;
EXEC @lock = sys.sp_getapplock @Resource = 'pix.schema.v1', @LockMode = 'Exclusive', @LockOwner = 'Transaction';
IF @lock < 0 THROW 51020, 'schema_lock_failed', 1;

IF OBJECT_ID('dbo.Accounts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Accounts (
        AccountId nvarchar(100) COLLATE Latin1_General_100_BIN2 PRIMARY KEY,
        AvailableCents bigint NOT NULL CHECK (AvailableCents >= 0),
        ReservedCents bigint NOT NULL DEFAULT 0 CHECK (ReservedCents >= 0)
    );
    CREATE TABLE dbo.Payments (
        PaymentId uniqueidentifier PRIMARY KEY,
        EndToEndId char(32) COLLATE Latin1_General_100_BIN2 NOT NULL UNIQUE,
        Pagador nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
        Recebedor nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
        ValorCentavos bigint NOT NULL CHECK (ValorCentavos > 0),
        Status varchar(20) NOT NULL CHECK (Status IN ('aceito','em_conciliacao','liquidado','rejeitado')),
        PixKey nvarchar(128) COLLATE Latin1_General_100_BIN2 NULL,
        ClientId nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
        OperationScope varchar(45) NOT NULL,
        IdempotencyKey nvarchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL,
        OriginalPaymentId uniqueidentifier NULL REFERENCES dbo.Payments(PaymentId),
        ProbeAttempts int NOT NULL DEFAULT 0,
        NextProbeAt datetime2(3) NULL,
        CommittedRefundCents bigint NOT NULL DEFAULT 0,
        CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT CK_Payments_Refunds CHECK (CommittedRefundCents BETWEEN 0 AND ValorCentavos),
        CONSTRAINT UQ_Payments_Idempotency UNIQUE(ClientId, OperationScope, IdempotencyKey)
    );
    CREATE INDEX IX_Payments_Unresolved ON dbo.Payments(Status,PaymentId);
    CREATE TABLE dbo.Outbox (
        EventId uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
        PaymentId uniqueidentifier NOT NULL UNIQUE REFERENCES dbo.Payments(PaymentId),
        TraceParent varchar(55) NULL,
        PublishedAt datetime2(3) NULL,
        CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_Outbox_Pending ON dbo.Outbox(CreatedAt,EventId) INCLUDE (PaymentId,PublishedAt) WHERE PublishedAt IS NULL;
    CREATE TABLE dbo.Inbox (
        EventId uniqueidentifier NOT NULL,
        Status varchar(20) NOT NULL,
        PaymentId uniqueidentifier NOT NULL REFERENCES dbo.Payments(PaymentId),
        CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
        PRIMARY KEY (EventId)
    );
    CREATE TABLE dbo.Ledger (
        EntryId bigint IDENTITY PRIMARY KEY,
        PaymentId uniqueidentifier NOT NULL UNIQUE REFERENCES dbo.Payments(PaymentId),
        AccountId nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL REFERENCES dbo.Accounts(AccountId),
        Kind varchar(12) NOT NULL CHECK (Kind IN ('debito', 'devolucao')),
        AmountCents bigint NOT NULL CHECK (AmountCents > 0),
        CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_Ledger_Account ON dbo.Ledger(AccountId,Kind) INCLUDE(AmountCents);
    INSERT INTO dbo.Accounts(AccountId, AvailableCents) VALUES (N'conta-a', 10000),(N'conta-b',10000),(N'account-a',10000),(N'account-b',10000);
END;
-- Make the English demo accounts available after upgrading an existing database.
IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE AccountId=N'account-a') INSERT INTO dbo.Accounts(AccountId, AvailableCents) VALUES (N'account-a', 10000);
IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE AccountId=N'account-b') INSERT INTO dbo.Accounts(AccountId, AvailableCents) VALUES (N'account-b', 10000);
IF COL_LENGTH('dbo.Outbox','TraceParent') IS NULL
    ALTER TABLE dbo.Outbox ADD TraceParent varchar(55) NULL;

IF COL_LENGTH('dbo.Payments','ProbeAttempts') IS NULL
    ALTER TABLE dbo.Payments ADD ProbeAttempts int NOT NULL DEFAULT 0 WITH VALUES;
IF COL_LENGTH('dbo.Payments','NextProbeAt') IS NULL
    ALTER TABLE dbo.Payments ADD NextProbeAt datetime2(3) NULL;
IF COL_LENGTH('dbo.Payments','PixKey') IS NULL
    ALTER TABLE dbo.Payments ADD PixKey nvarchar(128) COLLATE Latin1_General_100_BIN2 NULL;

IF OBJECT_ID('dbo.PaymentHistory','U') IS NULL
BEGIN
    CREATE TABLE dbo.PaymentHistory (
        PaymentId uniqueidentifier NOT NULL REFERENCES dbo.Payments(PaymentId),
        Version int NOT NULL CHECK (Version > 0),
        Status varchar(20) NOT NULL CHECK (Status IN ('aceito','em_conciliacao','liquidado','rejeitado')),
        AccountId nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL REFERENCES dbo.Accounts(AccountId),
        Kind varchar(12) NOT NULL CHECK (Kind IN ('pagamento','devolucao')),
        AmountCents bigint NOT NULL CHECK (AmountCents > 0),
        RecordedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
        PRIMARY KEY (PaymentId, Version)
    );
    -- Older volumes only retain their current state. Seed one observed state at migration time.
    INSERT INTO dbo.PaymentHistory(PaymentId,Version,Status,AccountId,Kind,AmountCents)
    SELECT PaymentId,1,Status,
        CASE WHEN OriginalPaymentId IS NULL THEN Pagador ELSE Recebedor END,
        CASE WHEN OriginalPaymentId IS NULL THEN 'pagamento' ELSE 'devolucao' END,ValorCentavos
    FROM dbo.Payments;
END;
IF OBJECT_ID('dbo.StatementProjection','U') IS NULL
BEGIN
    CREATE TABLE dbo.StatementProjection (
        PaymentId uniqueidentifier PRIMARY KEY,
        Version int NOT NULL,
        Status varchar(20) NOT NULL,
        AccountId nvarchar(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
        Kind varchar(12) NOT NULL,
        AmountCents bigint NOT NULL,
        RecordedAt datetime2(3) NOT NULL
    );
    CREATE INDEX IX_StatementProjection_Account ON dbo.StatementProjection(AccountId,RecordedAt,PaymentId);
END;

IF EXISTS (
    SELECT 1 FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
    WHERE i.object_id=OBJECT_ID('dbo.Inbox') AND i.is_primary_key=1 AND ic.key_ordinal > 1
)
BEGIN
    -- Preserve the old observations before replacing the former (EventId,Status) key.
    IF EXISTS (SELECT EventId FROM dbo.Inbox GROUP BY EventId HAVING COUNT(DISTINCT PaymentId) > 1)
        THROW 51021, 'ambiguous_inbox_event_requires_reconciliation', 1;
    EXEC sys.sp_rename 'dbo.Inbox', 'InboxLegacyObservations';
    EXEC(N'CREATE TABLE dbo.Inbox (
        EventId uniqueidentifier PRIMARY KEY, Status varchar(20) NOT NULL,
        PaymentId uniqueidentifier NOT NULL REFERENCES dbo.Payments(PaymentId),
        CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME()
    );
    WITH ordered AS (
        SELECT *, ROW_NUMBER() OVER (
            PARTITION BY EventId ORDER BY CASE WHEN Status = ''em_conciliacao'' THEN 1 ELSE 0 END, CreatedAt DESC
        ) AS position FROM dbo.InboxLegacyObservations
    )
    INSERT INTO dbo.Inbox(EventId,Status,PaymentId,CreatedAt)
    SELECT EventId,Status,PaymentId,CreatedAt FROM ordered WHERE position=1;');
END;

-- Older workers insert a second status for the same event. Keep their write
-- contract compatible while retaining one authoritative row per event.
EXEC(N'CREATE OR ALTER TRIGGER dbo.Inbox_CompatibleInsert ON dbo.Inbox
INSTEAD OF INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.Inbox b WITH (UPDLOCK,HOLDLOCK) ON b.EventId=i.EventId
        WHERE b.PaymentId <> i.PaymentId
    ) THROW 51012, ''conflicting_event'', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.Inbox b WITH (UPDLOCK,HOLDLOCK) ON b.EventId=i.EventId
        WHERE b.Status IN (''liquidado'',''rejeitado'') AND i.Status IN (''liquidado'',''rejeitado'')
          AND b.Status <> i.Status
    ) THROW 51007, ''conflicting_result'', 1;

    UPDATE b SET Status=i.Status
    FROM dbo.Inbox b JOIN inserted i ON b.EventId=i.EventId
    WHERE b.Status=''em_conciliacao'' AND i.Status IN (''liquidado'',''rejeitado'');

    INSERT INTO dbo.Inbox(EventId,Status,PaymentId,CreatedAt)
    SELECT i.EventId,i.Status,i.PaymentId,COALESCE(i.CreatedAt,SYSUTCDATETIME())
    FROM inserted i WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Inbox b WITH (UPDLOCK,HOLDLOCK) WHERE b.EventId=i.EventId
    );
END;');
IF OBJECT_ID('dbo.PixSchemaVersion','U') IS NULL
    CREATE TABLE dbo.PixSchemaVersion(Version int PRIMARY KEY, AppliedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME());
IF NOT EXISTS(SELECT 1 FROM dbo.PixSchemaVersion WHERE Version=1)
    INSERT INTO dbo.PixSchemaVersion(Version) VALUES(1);
COMMIT;
