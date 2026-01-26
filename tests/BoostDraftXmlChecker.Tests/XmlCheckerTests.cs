using BoostDraftXmlChecker.Core;

namespace BoostDraftXmlChecker.Tests;

public sealed class XmlValidatorTests
{
    private readonly XmlValidator _validator = new();

    [Fact]
    public void Valid_SimpleNestedTags_ReturnsTrue()
    {
        var input = "<Design><Code>hello world</Code></Design>";

        bool result = _validator.Validate(input);

        Assert.True(result);
    }

    [Fact]
    public void Invalid_UnclosedTag_ReturnsFalse()
    {
        var input = "<Design><Code>hello world</Code></Design><People>";

        bool result = _validator.Validate(input);

        Assert.False(result);
    }

    [Fact]
    public void Invalid_IncorrectNesting_ReturnsFalse()
    {
        var input = "<People><Design><Code>hello world</People></Code></Design>";

        bool result = _validator.Validate(input);

        Assert.False(result);
    }

    [Fact]
    public void Invalid_AttributeMismatch_ReturnsFalse()
    {
        var input = "<People age=\"1\">hello world</People>";

        bool result = _validator.Validate(input);

        Assert.False(result);
    }

    [Fact]
    public void Valid_AttributesMatchExactly_ReturnsTrue()
    {
        var input = "<People age=\"1\">hello</People age=\"1\">";

        bool result = _validator.Validate(input);

        Assert.True(result);
    }

    [Fact]
    public void Invalid_ClosingTagWithoutOpening_ReturnsFalse()
    {
        var input = "</People>";

        bool result = _validator.Validate(input);

        Assert.False(result);
    }

    [Fact]
    public void Invalid_OpeningTagWithoutClosing_ReturnsFalse()
    {
        var input = "<People>";

        bool result = _validator.Validate(input);

        Assert.False(result);
    }

    [Fact]
    public void Invalid_MalformedTag_ReturnsFalse()
    {
        var input = "<People";

        bool result = _validator.Validate(input);

        Assert.False(result);
    }

    /// <summary>
    /// This project is just a tag validator, as the assignment 
    /// requested. It doesn't validate XML files. So if we take
    /// just a regular "hello world" string, it should validate
    /// tags in it.
    /// </summary>
    [Fact]
    public void Valid_TextWithoutTags_ReturnsTrue()
    {
        var input = "hello world";

        bool result = _validator.Validate(input);

        Assert.True(result);
    }

    [Fact]
    public void Invalid_EmptyInput_ReturnsFalse()
    {
        var input = string.Empty;

        bool result = _validator.Validate(input);

        Assert.False(result);
    }
}
