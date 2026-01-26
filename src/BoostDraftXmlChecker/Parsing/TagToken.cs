namespace BoostDraftXmlChecker.Parsing;

public sealed class TagToken
{
    public string Name { get; }
    public TagType Type { get; }

    public TagToken(string name, TagType type)
    {
        Name = name;
        Type = type;
    }
}
