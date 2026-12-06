using System;
using Pix.Domain;

public static class Program
{
    public static int Main(string[] args)
    {
        bool invalid = args.Length != 0 && args[0] == "invalid";
        try
        {
            new PaymentRequest("payer", "receiver", invalid ? 0 : 8000).Validate();
            Console.WriteLine("accepted");
            return invalid ? 2 : 0;
        }
        catch (PixRuleException error)
        {
            Console.WriteLine("caught=" + error.Code);
            return invalid ? 0 : 3;
        }
    }
}
