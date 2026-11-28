using System.Text;

namespace PPIU_Enrollment_System.Data;

internal static class LoginPreferences
{
    private static readonly string FolderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PPIUEnrollmentSystem");

    private static readonly string FilePath = Path.Combine(FolderPath, "remembered-login.txt");

    public static string? Load()
    {
        try
        {
            return File.Exists(FilePath)
                ? File.ReadAllText(FilePath, Encoding.UTF8)
                : null;
        }
        catch
        {
            return null;
        }
    }

    public static void Save(string? usernameOrEmail)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail))
            {
                if (File.Exists(FilePath))
                    File.Delete(FilePath);

                return;
            }

            Directory.CreateDirectory(FolderPath);
            File.WriteAllText(FilePath, usernameOrEmail, Encoding.UTF8);
        }
        catch
        {
            // Remember-me is optional; ignore file-system errors.
        }
    }
}
