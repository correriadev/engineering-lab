-- This experiment deliberately adds an optional column without changing existing contracts.
-- Keep this migration idempotent and compatible with the baseline binary during rollback.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lock int;
EXEC @lock = sys.sp_getapplock @Resource = 'pix.schema.v1', @LockMode = 'Exclusive', @LockOwner = 'Transaction';
IF @lock < 0 THROW 51020, 'schema_lock_failed', 1;
IF COL_LENGTH('dbo.Payments', 'UpgradeNote') IS NULL
    ALTER TABLE dbo.Payments ADD UpgradeNote nvarchar(128) NULL;
IF NOT EXISTS (SELECT 1 FROM dbo.PixSchemaVersion WHERE Version=2)
    INSERT dbo.PixSchemaVersion(Version) VALUES (2);
COMMIT;
