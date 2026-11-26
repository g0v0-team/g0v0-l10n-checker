// Copyright (c) GooGuTeam <https://github.com/GooGuTeam>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using g0v0.LocalisationChecker.Checking;
using g0v0.LocalisationChecker.Model;
using g0v0.LocalisationChecker.Workspace;

namespace g0v0.LocalisationChecker.Tests;

/// <summary>
/// Runs the whole pipeline against real checkouts. The test is skipped unless both repositories are
/// present, so it acts as a local acceptance test rather than a CI requirement.
/// </summary>
[TestFixture]
public class EndToEndTests
{
    private const string osu_root = "D:/Projects/osu";
    private const string resources_root = "D:/Projects/osu-resources";

    private LoadedWorkspace workspace = null!;
    private List<Diagnostic> diagnostics = null!;

    [OneTimeSetUp]
    public void SetUp()
    {
        if (!Directory.Exists(osu_root) || !Directory.Exists(resources_root))
            Assert.Ignore("osu / osu-resources checkouts are not present on this machine");

        workspace = WorkspaceLoader.Load(osu_root, resources_root, []);

        IReadOnlyDictionary<LocalisationClass, MatchOutcome> matches =
            LocalisationMatcher.Match(workspace.Classes, workspace.Resources);

        var context = new CheckContext
        {
            Options = new CheckerOptions
            {
                DisabledRules = new HashSet<string>(StringComparer.Ordinal),
                SeverityOverrides = new Dictionary<string, Severity>(StringComparer.Ordinal),
            },
            Workspace = workspace,
            Matches = matches,
        };

        diagnostics = [.. CheckerRegistry.All.SelectMany(checker => checker.Run(context))];
    }

    [Test]
    public void Discovers_both_sides_of_the_localisation_pipeline()
    {
        Assert.That(workspace.Classes, Has.Count.GreaterThan(90), "localisation classes should have been found");
        Assert.That(workspace.Classes.All(cls => cls.Prefix.Length > 0), Is.True, "every class must yield a prefix");
        Assert.That(workspace.Resources.Count(r => r.InReverseScope), Is.GreaterThan(90), "game-scope resources should have been found");
        Assert.That(workspace.SkippedStringsFiles, Is.EqualTo(0), "no *Strings.cs file should lack a prefix");
    }

    [Test]
    public void Every_class_parses_at_least_one_member()
    {
        var empty = workspace.Classes.Where(cls => cls.Members.Count == 0).ToList();

        Assert.That(empty.Select(cls => cls.DisplayPath), Is.Empty);
    }

    [Test]
    public void No_class_declares_the_same_key_twice()
    {
        Assert.That(
            files(RuleIds.DUPLICATE_KEY_IN_CLASS),
            Is.Empty,
            "L10N004 should have no hits in this repository");
    }

    [Test]
    public void Every_doc_comment_matches_its_fallback()
    {
        Assert.That(
            files(RuleIds.DOC_FALLBACK_MISMATCH),
            Is.Empty,
            "L10N005 should have no hits in this repository");
    }

    [Test]
    public void A_correct_prefix_is_never_flagged_even_when_the_file_names_disagree()
    {
        // HUD/ColourHitError.resx belongs to ColourHitErrorMeterStrings.cs. Matching must go through
        // the prefix, so this class has to stay silent.
        Assert.That(
            files(RuleIds.PREFIX_MISMATCH).Where(file => file.Contains("ColourHitErrorMeterStrings", StringComparison.Ordinal)),
            Is.Empty);
    }

    [Test]
    public void Every_prefix_mismatch_comes_with_a_suggestion()
    {
        var mismatches = diagnostics.Where(d => d.RuleId == RuleIds.PREFIX_MISMATCH).ToList();

        Assert.That(mismatches, Is.Not.Empty, "this repository is known to contain prefix mismatches");
        Assert.That(mismatches.All(d => d.Suggestion is not null), Is.True);
    }

    [Test]
    public void Detects_the_known_upstream_prefix_mismatch()
    {
        // Canary for the rule that motivated this tool. Delete this assertion if upstream fixes the
        // file, and move the case into the unit tests instead.
        Assert.That(
            files(RuleIds.PREFIX_MISMATCH),
            Does.Contain("osu.Game/Localisation/HUD/SpectatorListStrings.cs"));
    }

    [Test]
    public void Detects_the_class_whose_prefix_points_at_a_neighbouring_ruleset()
    {
        Assert.That(
            files(RuleIds.PREFIX_MISMATCH),
            Does.Contain("osu.Game/Localisation/Taiko/TaikoEditorStrings.cs"));
    }

    [Test]
    public void Detects_the_class_that_has_no_resource_at_all()
    {
        Assert.That(
            files(RuleIds.PURE_CODE_CLASS),
            Does.Contain("osu.Game/Localisation/ScreenshotManagerStrings.cs"));
    }

    [Test]
    public void Reports_drift_in_both_directions()
    {
        Assert.That(files(RuleIds.MISSING_RESOURCE), Is.Not.Empty, "keys missing from the resources repository");
        Assert.That(files(RuleIds.ORPHAN_RESOURCE_KEY), Is.Not.Empty, "resource keys no class declares");
    }

    private List<string> files(string ruleId)
        => [.. diagnostics.Where(d => d.RuleId == ruleId).Select(d => d.File)];
}
