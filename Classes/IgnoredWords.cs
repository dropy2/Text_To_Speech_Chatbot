using System;
using System.Collections.Generic;
using System.Linq;

namespace TTSBot;

/// <summary>Messages that contain one of these words, in upper or lower case, are not spoken.</summary>
public class IgnoredWords
{
    private const string fileName = "ignoredWords.json";

    private readonly HashSet<string> words = new(StringComparer.OrdinalIgnoreCase);

    public IgnoredWords()
    {
        DataFile.ImportFromOldLocation(fileName);

        foreach (string? word in DataFile.Load<List<string?>>(DataFile.PathOf(fileName)) ?? new())
        {
            // An empty word is contained in every message and would silence the bot completely.
            if (!string.IsNullOrWhiteSpace(word)) words.Add(word);
        }
    }

    public bool AddWord(string word) => !string.IsNullOrWhiteSpace(word) && words.Add(word);

    public bool RemoveWord(string word) => words.Remove(word);

    public bool ContainsIgnoredWord(string message)
    {
        return words.Any(word => message.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    public bool Save() => DataFile.Save(DataFile.PathOf(fileName), words);
}
