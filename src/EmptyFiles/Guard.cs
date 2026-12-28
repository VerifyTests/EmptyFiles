namespace EmptyFiles;

static class Guard
{
    public static FileInfo FileExists(string path, [CallerArgumentExpression("path")] string argumentName = "")
    {
        AgainstNullOrEmpty(path, argumentName);
        var file = new FileInfo(path);
        if (!file.Exists)
        {
            throw new ArgumentException($"File not found. Path: {path}");
        }

        return file;
    }

    public static void AgainstNullOrEmpty(string value, [CallerArgumentExpression("value")] string argumentName = "")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentNullException(argumentName);
        }
    }

    public static string ValidExtension(string extension, [CallerArgumentExpression(nameof(extension))] string argumentName = "")
    {
        if (extension.Length == 0)
        {
            throw new ArgumentNullException(argumentName);
        }

        if (extension.StartsWith('.'))
        {
            return extension;
        }

        return $".{extension}";
    }
}