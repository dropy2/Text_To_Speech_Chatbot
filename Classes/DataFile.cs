using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace TTSBot;

/// <summary>
/// Loads and saves the JSON files in the "data" folder. Every class that stores something uses this.
/// </summary>
public static class DataFile
{
    private static readonly JsonSerializerSettings loadSettings = new() { NullValueHandling = NullValueHandling.Ignore };

    /// <summary>The "data" folder relative to the working directory.</summary>
    public static string Folder { get; } = Path.Combine(Directory.GetCurrentDirectory(), "data");

    public static string PathOf(string fileName) => Path.Combine(Folder, fileName);

    /// <summary>
    /// Reads a file. Returns null if it does not exist or cannot be read. A damaged file is kept
    /// as "[name].corrupt" so that saving the defaults afterwards does not destroy it.
    /// </summary>
    public static T? Load<T>(string path) where T : class
    {
        if (!File.Exists(path)) return null;

        try
        {
            return JsonConvert.DeserializeObject<T>(File.ReadAllText(path), loadSettings);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Could not load {path}: {ex}");
            try { File.Copy(path, path + ".corrupt", overwrite: true); }
            catch (Exception copyException) { Debug.WriteLine(copyException); }
            return null;
        }
    }

    /// <summary>
    /// Writes to a temporary file first and then swaps it in, so that a crash or power cut
    /// halfway through cannot leave a half written file behind.
    /// </summary>
    public static bool Save(string path, object data)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temporaryPath = path + ".tmp";
            File.WriteAllText(temporaryPath, JsonConvert.SerializeObject(data));
            File.Move(temporaryPath, path, overwrite: true);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Could not save {path}: {ex}");
            return false;
        }
    }

    /// <summary>
    /// Older versions kept the word lists next to the program files instead of in <see cref="Folder"/>.
    /// For the single file download that was a hidden folder under %TEMP%\.net which changes with every
    /// version. If there is no file in the data folder yet, the most recent old one is copied over.
    /// </summary>
    public static void ImportFromOldLocation(string fileName)
    {
        string path = PathOf(fileName);
        if (File.Exists(path)) return;

        try
        {
            string besideProgram = Path.Combine(AppContext.BaseDirectory, "data", fileName);
            string extractFolder = Path.Combine(Path.GetTempPath(), ".net",
                Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? "");

            string? oldFile = File.Exists(besideProgram)
                ? besideProgram
                : !Directory.Exists(extractFolder)
                    ? null
                    : Directory.GetDirectories(extractFolder)
                        .Select(folder => Path.Combine(folder, "data", fileName))
                        .Where(File.Exists)
                        .MaxBy(File.GetLastWriteTimeUtc);

            if (oldFile == null) return;

            Directory.CreateDirectory(Folder);
            File.Copy(oldFile, path);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Could not import {fileName}: {ex}");
        }
    }
}
