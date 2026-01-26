namespace BoostDraftXmlChecker.Parsing;

public sealed class TagScanner
{
    private readonly string _input;
    private int _index;

    public bool CompletedSuccessfully { get; private set; } = true;

    public TagScanner(string input)
    {
        _input = input;
        _index = 0;
    }

    public bool TryGetNextToken(out TagToken token)
    {
        token = null!;

        while (_index < _input.Length)
        {
            if (_input[_index] != '<')
            {
                _index++;
                continue;
            }

            int tagStart = _index;
            int tagEnd = _input.IndexOf('>', tagStart + 1);

            if (tagEnd == -1)
            {
                CompletedSuccessfully = false;
                return false;
            }

            string content = _input.Substring(tagStart + 1, tagEnd - tagStart - 1);

            _index = tagEnd + 1;

            if (string.IsNullOrWhiteSpace(content))
            {
                CompletedSuccessfully = false;
                return false;
            }

            bool isClosing = content[0] == '/';
            string tagName = isClosing ? content.Substring(1) : content;

            if (string.IsNullOrWhiteSpace(tagName))
            {
                CompletedSuccessfully = false;
                return false;
            }

            token = new TagToken(
                tagName,
                isClosing ? TagType.Closing : TagType.Opening
            );

            return true;
        }

        return false;
    }
}
