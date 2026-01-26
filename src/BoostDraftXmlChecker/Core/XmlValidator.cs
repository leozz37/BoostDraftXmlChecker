using BoostDraftXmlChecker.Parsing;

namespace BoostDraftXmlChecker.Core;

public sealed class XmlValidator
{
    public bool Validate(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        var stack = new Stack<string>();
        var scanner = new TagScanner(input);

        while (scanner.TryGetNextToken(out var token))
        {
            if (token.Type == TagType.Opening)
            {
                stack.Push(token.Name);
            }
            else
            {
                if (stack.Count == 0)
                    return false;

                var expected = stack.Pop();
                if (!string.Equals(expected, token.Name, StringComparison.Ordinal))
                    return false;
            }
        }

        return stack.Count == 0 && scanner.CompletedSuccessfully;
    }
}
