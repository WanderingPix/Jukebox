namespace Jukebox.Utilities;

public static class StringUtilities
{
    public static string GetShortenedString(this string str, int maxLength)
    {
        string result = str;
        if (str.Length > 40) result = str.Substring(0, maxLength - 3) + "...";
        return result;
    }
}