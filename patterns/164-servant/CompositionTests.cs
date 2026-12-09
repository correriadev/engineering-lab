using System.Data;
using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Servant")]
    public void One_masking_servant_formats_two_receipt_types_without_modifying_finances()
    {
        IReceiptIdentity[] receipts = [new OutgoingReceipt("123456"), new RefundReceipt("654321")];
        Assert.Equal(new[] { "***456", "***321" }, receipts.Select(ReceiptPrivacy.Mask));
        var balance = new Balance(8000);
        string UnsafeRender(IReceiptIdentity receipt) { balance.Reserve(1); return ReceiptPrivacy.Mask(receipt); }
        UnsafeRender(receipts[0]); Assert.Equal(7999, balance.Available);
    }
}
