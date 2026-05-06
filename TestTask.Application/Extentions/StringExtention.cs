namespace TestTask.Application.Extentions;

public static class StringExtention
{
    public static string[] Trim(this string[] source)
    {
        var result = new string[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            result[i] = source[i].Trim();
        }

        return result;
    }
}
