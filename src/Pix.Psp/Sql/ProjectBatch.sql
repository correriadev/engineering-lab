SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lock int;
EXEC @lock = sys.sp_getapplock @Resource = 'pix.projection', @LockMode = 'Exclusive', @LockOwner='Transaction';
IF @lock < 0 THROW 51020, 'projection_lock_failed', 1;

-- Advance each stream in version order. A global cursor based on an identity allocated
-- before commit could skip events committed later by a slower transaction.
DECLARE @batch TABLE (
    PaymentId uniqueidentifier PRIMARY KEY, Version int, Status varchar(20), AccountId nvarchar(100),
    Kind varchar(12), AmountCents bigint, RecordedAt datetime2(3)
);
INSERT INTO @batch
SELECT TOP (@limit) e.PaymentId,e.Version,e.Status,e.AccountId,e.Kind,e.AmountCents,e.RecordedAt
FROM dbo.PaymentHistory e LEFT JOIN dbo.StatementProjection s ON s.PaymentId=e.PaymentId
WHERE e.Version = COALESCE(s.Version,0) + 1
ORDER BY e.RecordedAt,e.PaymentId;
DECLARE @count int = @@ROWCOUNT;

UPDATE s SET Version=b.Version,Status=b.Status,RecordedAt=b.RecordedAt
FROM dbo.StatementProjection s JOIN @batch b ON b.PaymentId=s.PaymentId;
INSERT INTO dbo.StatementProjection(PaymentId,Version,Status,AccountId,Kind,AmountCents,RecordedAt)
SELECT b.PaymentId,b.Version,b.Status,b.AccountId,b.Kind,b.AmountCents,b.RecordedAt
FROM @batch b WHERE NOT EXISTS(SELECT 1 FROM dbo.StatementProjection s WHERE s.PaymentId=b.PaymentId);
COMMIT;
SELECT @count;
