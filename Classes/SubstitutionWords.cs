using ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace TTSBot;

/// <summary>Replaces words and regular expression matches in a message before it is spoken.</summary>
public class SubstitutionWords
{
    private const string fileName = "substitutionWords.json";

    // A badly written pattern can take practically forever on some messages. Give up on it instead.
    private static readonly TimeSpan matchTimeout = TimeSpan.FromMilliseconds(250);

    private readonly SubWords subwords;

    // Built from subwords when first needed, and again after a change.
    private Regex? wordRegex;
    private List<(Regex regex, List<string> substitutes)>? patterns;

    public SubstitutionWords()
    {
        DataFile.ImportFromOldLocation(fileName);
        subwords = DataFile.Load<SubWords>(DataFile.PathOf(fileName)) ?? new SubWords();
    }

    public string Apply(string message, bool substituteWords, bool substitutePatterns)
    {
        if (substituteWords && subwords.words.Count > 0)
        {
            try
            {
                wordRegex ??= BuildWordRegex(subwords.words.Keys);
                message = wordRegex.Replace(message, match =>
                    subwords.words.TryGetValue(Regex.Escape(match.Value), out List<string>? substitutes) && substitutes is { Count: > 0 }
                        ? substitutes.PickRandom()
                        : match.Value);
            }
            catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException)
            {
                Debug.WriteLine(ex);
            }
        }

        if (substitutePatterns && subwords.regularexpressions.Count > 0)
        {
            patterns ??= BuildPatterns();
            foreach (var (regex, substitutes) in patterns)
            {
                try
                {
                    message = regex.Replace(message, substitutes.PickRandom());
                }
                catch (RegexMatchTimeoutException ex)
                {
                    Debug.WriteLine(ex);
                }
            }
        }

        return message;
    }

    public void AddWordPair(string word, string wordToSubstitute)
    {
        subwords.words[Regex.Escape(word)] = wordToSubstitute.Split(',').ToList();
        wordRegex = null;
    }

    public bool RemoveWord(string word)
    {
        wordRegex = null;
        return subwords.words.Remove(Regex.Escape(word));
    }

    /// <summary>Returns false if the pattern is not a valid regular expression.</summary>
    public bool AddRegularExpressionSubPair(string pattern, string wordToSubstitute)
    {
        if (CreateRegex(pattern) == null) return false;

        subwords.regularexpressions[pattern] = wordToSubstitute.Split(',').ToList();
        patterns = null;
        return true;
    }

    public bool RemoveRegularExpressionSubPair(string pattern)
    {
        patterns = null;
        return subwords.regularexpressions.Remove(pattern);
    }

    public bool Save() => DataFile.Save(DataFile.PathOf(fileName), subwords);

    private static Regex BuildWordRegex(IEnumerable<string> escapedWords)
    {
        // Longest first, so that ":))" is not taken for ":)".
        IEnumerable<string> alternatives = escapedWords
            .OrderByDescending(word => word.Length)
            .Select(WithBoundaries);

        return new Regex(string.Join("|", alternatives), RegexOptions.None, matchTimeout);
    }

    /// <summary>
    /// Match whole words only. \b needs a letter or digit on one side, so for something like "&lt;3" it can
    /// only be used at the end that has one.
    /// </summary>
    private static string WithBoundaries(string escapedWord)
    {
        string word = Regex.Unescape(escapedWord);
        string start = word.Length > 0 && IsWordCharacter(word[0]) ? @"\b" : "";
        string end = word.Length > 0 && IsWordCharacter(word[^1]) ? @"\b" : "";
        return $"{start}(?:{escapedWord}){end}";
    }

    private static bool IsWordCharacter(char character) => char.IsLetterOrDigit(character) || character == '_';

    private List<(Regex, List<string>)> BuildPatterns()
    {
        var result = new List<(Regex, List<string>)>();
        foreach (var (pattern, substitutes) in subwords.regularexpressions)
        {
            Regex? regex = CreateRegex(pattern);
            if (regex != null && substitutes is { Count: > 0 }) result.Add((regex, substitutes));
        }
        return result;
    }

    private static Regex? CreateRegex(string pattern)
    {
        try
        {
            return new Regex(pattern, RegexOptions.None, matchTimeout);
        }
        catch (ArgumentException ex)
        {
            Debug.WriteLine(ex);
            return null;
        }
    }
}

[Serializable]
public class SubWords
{
    public Dictionary<string, List<string>> words = new();
    public Dictionary<string, List<string>> regularexpressions = new();
}
