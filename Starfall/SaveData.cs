using System;
using System.IO;

namespace Starfall;

// Stores the high score in a small text file in the user's local application data folder.
// Any file problem is ignored: the game must never crash because of saving.
public static class SaveData
{
    private static string Folder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Starfall");

    private static string FilePath => Path.Combine(Folder, "highscore.txt");

    public static int LoadHighScore()
    {
        try
        {
            if (File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath).Trim(), out int value))
                return Math.Max(0, value);
        }
        catch (Exception)
        {
            // unreadable file -> start from zero
        }

        return 0;
    }

    public static void SaveHighScore(int score)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, score.ToString());
        }
        catch (Exception)
        {
            // could not save -> the game continues normally
        }
    }
}
