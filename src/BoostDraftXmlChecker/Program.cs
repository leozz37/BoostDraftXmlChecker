using BoostDraftXmlChecker.Core;

class Program
{
    static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Invalid");
            return 1;
        }

        var validator = new XmlValidator();
        bool isValid = validator.Validate(args[0]);

        Console.WriteLine(isValid ? "Valid" : "Invalid");
        return isValid ? 0 : 1;
    }
}
