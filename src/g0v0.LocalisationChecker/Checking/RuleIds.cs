// Copyright (c) GooGuTeam <https://github.com/GooGuTeam>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace g0v0.LocalisationChecker.Checking;

/// <summary>
/// Stable identifiers for every rule the checker implements. These appear in output, in baselines
/// and in CI annotations, so they must never be renumbered.
/// </summary>
internal static class RuleIds
{
    /// <summary>A member's key is not defined in its resource file.</summary>
    public const string MISSING_RESOURCE = "L10N001";

    /// <summary>A resource key has no matching localisation member.</summary>
    public const string ORPHAN_RESOURCE_KEY = "L10N002";

    /// <summary>The <c>prefix</c> constant does not match any resource name.</summary>
    public const string PREFIX_MISMATCH = "L10N003";

    /// <summary>Two members of the same class use the same key.</summary>
    public const string DUPLICATE_KEY_IN_CLASS = "L10N004";

    /// <summary>A member's XML doc text and its fallback text disagree.</summary>
    public const string DOC_FALLBACK_MISMATCH = "L10N005";

    /// <summary>A base resource has no paired <c>.zh.resx</c>.</summary>
    public const string MISSING_ZH_TRANSLATION = "L10N006";

    /// <summary>A resource key is not lowercase snake_case.</summary>
    public const string KEY_NAMING_VIOLATION = "L10N007";

    /// <summary>A localisation class has no resource at all (not translatable).</summary>
    public const string PURE_CODE_CLASS = "L10N008";

    /// <summary>A resource file is claimed by no localisation class.</summary>
    public const string ORPHAN_RESX_FILE = "L10N009";

    /// <summary>Two scanned files derive the same resource name.</summary>
    public const string DUPLICATE_RESOURCE_NAME = "L10N010";

    public static readonly IReadOnlyList<string> ALL =
    [
        MISSING_RESOURCE,
        ORPHAN_RESOURCE_KEY,
        PREFIX_MISMATCH,
        DUPLICATE_KEY_IN_CLASS,
        DOC_FALLBACK_MISMATCH,
        MISSING_ZH_TRANSLATION,
        KEY_NAMING_VIOLATION,
        PURE_CODE_CLASS,
        ORPHAN_RESX_FILE,
        DUPLICATE_RESOURCE_NAME,
    ];

    /// <summary>
    /// Human-readable titles, used as the <c>title=</c> of a GitHub annotation and as the
    /// <c>shortDescription</c> of a SARIF rule.
    /// </summary>
    public static string Title(string ruleId) => ruleId switch
    {
        MISSING_RESOURCE => "Missing resource key",
        ORPHAN_RESOURCE_KEY => "Orphan resource key",
        PREFIX_MISMATCH => "Prefix mismatch",
        DUPLICATE_KEY_IN_CLASS => "Duplicate key in class",
        DOC_FALLBACK_MISMATCH => "Documentation/fallback mismatch",
        MISSING_ZH_TRANSLATION => "Missing zh translation",
        KEY_NAMING_VIOLATION => "Key naming violation",
        PURE_CODE_CLASS => "Class has no resource",
        ORPHAN_RESX_FILE => "Orphan resource file",
        DUPLICATE_RESOURCE_NAME => "Duplicate resource name",
        _ => ruleId,
    };

    /// <summary>
    /// One sentence per rule explaining what it means for the localisation pipeline. Used as the
    /// <c>fullDescription</c> of a SARIF rule, where GitHub shows it next to every alert.
    /// </summary>
    public static string Description(string ruleId) => ruleId switch
    {
        MISSING_RESOURCE =>
            "A localisation member declares a key that its resource file does not define. The runtime "
            + "lookup falls back to the C# string, so the string can never be translated.",
        ORPHAN_RESOURCE_KEY =>
            "A resource file defines a key that no localisation member declares. The translation is dead "
            + "weight, because no code path ever reads it.",
        PREFIX_MISMATCH =>
            "A class's prefix constant does not name an existing resource, so the class reads from the "
            + "wrong resource or from none at all and is permanently untranslatable.",
        DUPLICATE_KEY_IN_CLASS =>
            "Two members of one class declare the same key, so both resolve to the same resource entry "
            + "and cannot be translated independently.",
        DOC_FALLBACK_MISMATCH =>
            "A member's XML documentation and its English fallback disagree. One of the two is stale, "
            + "and translators read the doc while players see the fallback.",
        MISSING_ZH_TRANSLATION =>
            "A base resource file has no paired .zh.resx, so every string it defines falls back to "
            + "English for Chinese players.",
        KEY_NAMING_VIOLATION =>
            "A resource key is not lowercase snake_case. osu! keys are conventionally snake_case with "
            + "optional dotted groups, which is what the rest of the pipeline assumes.",
        PURE_CODE_CLASS =>
            "A localisation class names no resource at all, so every string in it is permanently "
            + "untranslatable. The runtime tolerates this, which is why it is a warning.",
        ORPHAN_RESX_FILE =>
            "A resource file in the scanned tree is claimed by no localisation class, so its strings "
            + "are unreachable.",
        DUPLICATE_RESOURCE_NAME =>
            "Two scanned files derive the same resource name, so the runtime resolves them to a single "
            + "manifest entry and the other one is never loaded.",
        _ => Title(ruleId),
    };

    /// <summary>
    /// Where the rules are documented. A SARIF rule's <c>helpUri</c> and <c>help.text</c> both point
    /// here, so the two can never disagree about where to look.
    /// </summary>
    public const string DOCUMENTATION_URL =
        "https://github.com/g0v0-team/g0v0-l10n-checker/blob/main/README.md#rules";

    /// <summary>Long-form help for one rule, used as the <c>help.text</c> of a SARIF rule.</summary>
    public static string Help(string ruleId)
        => $"{Description(ruleId)}\n\nSee {DOCUMENTATION_URL} for what every rule does and which severity it defaults to.";
}
