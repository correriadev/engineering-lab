SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @scope varchar(45) = CASE WHEN @originalId IS NULL THEN 'iniciar' ELSE 'devolver:' + CONVERT(varchar(36),@originalId) END;
-- The per-command lock protects the absent idempotency row as well as duplicate concurrent submissions.
DECLARE @resource nvarchar(255) = N'pix.command.' + CONVERT(varchar(64), HASHBYTES('SHA2_256',
    CONCAT(@clientId, N'|', @scope, N'|', @key)), 2), @lock int;
EXEC @lock = sys.sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction';
IF @lock < 0 THROW 51020, 'command_lock_failed', 1;
-- Replays also require the original recipient’s simulated account identity.
IF @originalId IS NOT NULL
BEGIN
    DECLARE @originalReceiver nvarchar(100);
    SELECT @originalReceiver = Recebedor FROM dbo.Payments WHERE PaymentId = @originalId;
    IF @originalReceiver IS NULL THROW 51004, 'pagamento_inexistente', 1;
    IF @receiverAccount COLLATE Latin1_General_100_BIN2 <> @originalReceiver THROW 51008, 'recebedor_nao_autorizado', 1;
END;
DECLARE @found uniqueidentifier, @oldAmount bigint, @oldPayer nvarchar(100), @oldReceiver nvarchar(100), @oldPixKey nvarchar(128);
SELECT @found = PaymentId,@oldAmount = ValorCentavos,@oldPayer = Pagador,@oldReceiver = Recebedor,@oldPixKey = PixKey
FROM dbo.Payments WHERE ClientId = @clientId AND OperationScope = @scope AND IdempotencyKey = @key;
IF @found IS NOT NULL
BEGIN
    IF @amount <> @oldAmount OR (@originalId IS NULL AND
        (@payer COLLATE Latin1_General_100_BIN2 <> @oldPayer OR ISNULL(@pixKey,N'') COLLATE Latin1_General_100_BIN2 <> ISNULL(@oldPixKey,N'') OR (@pixKey IS NULL AND @receiver COLLATE Latin1_General_100_BIN2 <> @oldReceiver)))
        THROW 51001, 'idempotencia_conflito', 1;
    SET @paymentId = @found;
END
ELSE
BEGIN
    IF @originalId IS NULL
    BEGIN
        UPDATE dbo.Accounts SET AvailableCents = AvailableCents - @amount, ReservedCents = ReservedCents + @amount
        WHERE AccountId = @payer AND AvailableCents >= @amount;
        IF @@ROWCOUNT = 0
        BEGIN
            IF NOT EXISTS(SELECT 1 FROM dbo.Accounts WHERE AccountId = @payer)
                THROW 51002, 'conta_inexistente', 1;
            THROW 51003, 'saldo_insuficiente', 1;
        END;
    END
    ELSE
    BEGIN
        DECLARE @originalStatus varchar(20), @originalParent uniqueidentifier;
        SELECT @payer = Recebedor,@receiver = Pagador,@originalStatus = Status,@originalParent = OriginalPaymentId
        FROM dbo.Payments WITH (UPDLOCK) WHERE PaymentId = @originalId;
        IF @originalStatus IS NULL THROW 51004, 'pagamento_inexistente', 1;
        IF @originalStatus <> 'liquidado' OR @originalParent IS NOT NULL THROW 51005, 'origem_invalida', 1;
        UPDATE dbo.Payments SET CommittedRefundCents = CommittedRefundCents + @amount
        WHERE PaymentId = @originalId AND ValorCentavos - CommittedRefundCents >= @amount;
        IF @@ROWCOUNT = 0 THROW 51006, 'devolucao_excede_original', 1;
    END;
    INSERT INTO dbo.Payments(PaymentId,EndToEndId,Pagador,Recebedor,ValorCentavos,Status,ClientId,OperationScope,IdempotencyKey,OriginalPaymentId,PixKey)
    VALUES (@paymentId,@e2e,@payer,@receiver,@amount,'aceito',@clientId,@scope,@key,@originalId,@pixKey);
    INSERT INTO dbo.PaymentHistory(PaymentId,Version,Status,AccountId,Kind,AmountCents)
    VALUES (@paymentId,1,'aceito',CASE WHEN @originalId IS NULL THEN @payer ELSE @receiver END,
        CASE WHEN @originalId IS NULL THEN 'pagamento' ELSE 'devolucao' END,@amount);
    INSERT INTO dbo.Outbox(PaymentId,TraceParent) VALUES (@paymentId,@traceParent);
END;
COMMIT;
SELECT @paymentId;
