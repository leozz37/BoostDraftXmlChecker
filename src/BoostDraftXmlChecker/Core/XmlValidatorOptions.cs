namespace BoostDraftXmlChecker.Core;

/// <summary>
/// Configuration options for <see cref="XmlValidator"/>.
///
/// This class is intentionally minimal and is included to allow
/// future extensions (e.g. supporting additional XML rules) without
/// changing the validator’s public API. It is not required for the
/// current validation logic!
/// </summary>
public sealed class XmlValidatorOptions
{
    public bool AllowSelfClosingTags { get; init; } = false;
}
