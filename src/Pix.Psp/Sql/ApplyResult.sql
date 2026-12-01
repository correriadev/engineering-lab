SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lock int, @eventLock nvarchar(255) = CONCAT('pix.event.', CONVERT(char(36), @eventId));
EXEC @lock = sys.sp_getapplock @Resource = @eventLock, @LockMode = 'Exclusive', @LockOwner = 'Transaction';
IF @lock < 0 THROW 51020, 'event_lock_failed', 1;
DECLARE @state varchar(20),@payer nvarchar(100),@receiver nvarchar(100),@amount bigint,@originalId uniqueidentifier;
SELECT @state = Status,@payer = Pagador,@receiver = Recebedor,@amount = ValorCentavos,@originalId = OriginalPaymentId
FROM dbo.Payments WITH (UPDLOCK) WHERE PaymentId = @paymentId;
IF @state IS NULL THROW 51004, 'pagamento_inexistente', 1;

DECLARE @seen uniqueidentifier;
SELECT @seen = PaymentId FROM dbo.Inbox WHERE EventId = @eventId;
IF @seen IS NOT NULL AND @seen <> @paymentId THROW 51012, 'evento_conflitante', 1;
IF @state IN ('liquidado','rejeitado') AND @status IN ('liquidado','rejeitado') AND @state <> @status
    THROW 51007, 'resultado_conflitante', 1;
IF @seen IS NULL
    INSERT INTO dbo.Inbox(EventId, Status, PaymentId) VALUES (@eventId, @status, @paymentId);
ELSE IF @status IN ('liquidado','rejeitado')
    UPDATE dbo.Inbox SET Status = @status WHERE EventId = @eventId AND Status = 'em_conciliacao';
DECLARE @changed bit = 0;
IF @state NOT IN ('liquidado','rejeitado') AND @status <> @state
BEGIN
    IF @originalId IS NULL AND @status IN ('liquidado','rejeitado')
    BEGIN
        UPDATE dbo.Accounts SET ReservedCents = ReservedCents - @amount,
            AvailableCents = AvailableCents + CASE WHEN @status = 'rejeitado' THEN @amount ELSE 0 END
        WHERE AccountId = @payer;
        IF @status = 'liquidado'
            INSERT INTO dbo.Ledger(PaymentId,AccountId,Kind,AmountCents) VALUES (@paymentId,@payer,'debito',@amount);
    END;
    IF @originalId IS NOT NULL AND @status = 'liquidado'
    BEGIN
        UPDATE dbo.Accounts SET AvailableCents = AvailableCents + @amount WHERE AccountId = @receiver;
        INSERT INTO dbo.Ledger(PaymentId,AccountId,Kind,AmountCents) VALUES (@paymentId,@receiver,'devolucao',@amount);
    END;
    IF @originalId IS NOT NULL AND @status = 'rejeitado'
        UPDATE dbo.Payments SET CommittedRefundCents = CommittedRefundCents - @amount WHERE PaymentId = @originalId;
    UPDATE dbo.Payments SET Status = @status WHERE PaymentId = @paymentId;
    -- The payment row lock serializes all writers to its event stream.
    INSERT INTO dbo.PaymentHistory(PaymentId,Version,Status,AccountId,Kind,AmountCents)
    SELECT @paymentId,MAX(Version)+1,@status,
        CASE WHEN @originalId IS NULL THEN @payer ELSE @receiver END,
        CASE WHEN @originalId IS NULL THEN 'pagamento' ELSE 'devolucao' END,@amount
    FROM dbo.PaymentHistory WHERE PaymentId=@paymentId;
    SET @changed = 1;
END;
COMMIT;
SELECT @changed;
