namespace InstantPayments.Lessons.Operations.Portal;
public interface IPageDriver { string Read(string selector); void Click(string selector); }
public sealed class ReceiptPageObject(IPageDriver driver, string submitSelector, string statusSelector)
{
    public void Submit() => driver.Click(submitSelector);
    public string Status() => driver.Read(statusSelector);
}
