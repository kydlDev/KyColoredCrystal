// CommentRulesTests.cs - comment blocks use full lines: no line of a block holds only one word.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using KyColoredCrystal.Tests.Common;

namespace KyColoredCrystal.Tests.Integration;

/// <summary>
///     User, 2026-12-12 and 2026-12-22: a comment block is one phrase broken into lines of at most 120 characters,
///     never one word per line, and a text in the code is not cut in the middle of a word. The cleanup only looks for
///     lines that are too long. Assets/Kydl.Ui is a copy of KydlCore's files and is checked there.
/// </summary>
[TestFixture]
public class CommentRulesTests
{
    private static readonly Regex Comment = new(@"^\s*(///|//)\s?(?<text>.*)$");
    private static readonly Regex Tag = new(@"^</?\w+[^>]*>$");
    private static readonly Regex CutText = new(@"[A-Za-z]""\s*\+$");
    private static readonly Regex RestOfWord = new(@"^\s*[$@]*""[a-z]");

    private static IEnumerable<string> Files()
    {
        string unity = Path.GetFullPath(Path.Combine(TestPaths.ModDir, "..", "KyColoredCrystal-Unity", "Assets"));
        return new[]
            {
                TestPaths.Src, TestPaths.TestsRoot, Path.Combine(unity, "KyColoredCrystal_UI"),
                Path.Combine(unity, "Editor")
            }.Where(Directory.Exists).SelectMany(dir => Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories))
            .Where(file => !Regex.IsMatch(file, @"[\\/](obj|bin|_quality|Kydl)[\\/]"));
    }

    private static bool IsOneWord(string line, string before)
    {
        string text = Comment.Match(line).Groups["text"].Value.Trim();
        string textBefore = Comment.Match(before).Groups["text"].Value.Trim();
        bool sameBlock = Comment.IsMatch(line) && Comment.IsMatch(before);
        bool oneWord = text.Length > 0 && !text.Contains(" ");
        bool tag = Tag.IsMatch(text) || Tag.IsMatch(textBefore);
        bool cutWord = CutText.IsMatch(before) && RestOfWord.IsMatch(line);
        return cutWord || (sameBlock && oneWord && !tag);
    }

    [TestCase("    /// after", "    /// a longer line of the same block", true)]
    [TestCase("    /// two words", "    /// a longer line of the same block", false)]
    [TestCase("    /// </summary>", "    /// a longer line of the same block", false)]
    [TestCase("    // alone", "    int code = 1;", false)]
    [TestCase("        \"g\"", "        \"runnin\" +", true)]
    [TestCase("        \"goes on here\"", "        \"a text that \" +", false)]
    public void IsOneWord_FindsShortCommentLinesAndCutWords(string line, string before, bool want)
    {
        Assert.That(IsOneWord(line, before), Is.EqualTo(want));
    }

    [Test]
    public void NoCommentLineAndNoCutText_HoldsOnlyOneWord()
    {
        var found = new List<string>();
        foreach (string file in Files())
        {
            string[] lines = File.ReadAllLines(file);
            for (int i = 1; i < lines.Length; i++)
            {
                if (IsOneWord(lines[i], lines[i - 1]))
                {
                    found.Add($"{Path.GetFileName(file)}:{i + 1} {lines[i].Trim()}");
                }
            }
        }

        Assert.That(found, Is.Empty, "reword the comment or join the text");
    }
}
