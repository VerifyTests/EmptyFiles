namespace EmptyFiles;

public class EmptyFile
{
    // Every extracted template gets the same timestamp. AllFiles.IsEmptyFile relies on it to
    // recognize files created from a template, so it has to be the same after the temp
    // directory is cleaned, and in the next version of this package.
    // Kept as UTC, since converting to local time loads the time zone data, which adds about
    // 2ms to the first use of AllFiles.
    static readonly DateTime templateTimeUtc = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public string Path
    {
        get
        {
            if (!embedded)
            {
                return path!;
            }

            // The temp directory can be cleaned while this process is running, so having
            // extracted the file once does not mean it is still there.
            var current = path;
            if (current != null &&
                File.Exists(current))
            {
                return current;
            }

            lock (sync)
            {
                return path = Extract();
            }
        }
    }

    public DateTime LastWriteTime => embedded ? templateTimeUtc.ToLocalTime() : lastWriteTime;

    DateTime LastWriteTimeUtc => embedded ? templateTimeUtc : lastWriteTime.ToUniversalTime();

    public Category Category { get; }
    public string Extension { get; }
    internal string ResourceName { get; }

    volatile string? path;
    readonly DateTime lastWriteTime;
    readonly bool embedded;
    readonly object sync = new();

    internal static EmptyFile Embedded(Category category, string extension, string resourceName) =>
        new(category, extension, resourceName);

    EmptyFile(Category category, string extension, string resourceName)
    {
        Category = category;
        Extension = extension;
        ResourceName = resourceName;
        embedded = true;
    }

    public EmptyFile(string path, in DateTime lastWriteTime, in Category category)
    {
        Guard.AgainstNullOrEmpty(path);
        this.path = path;
        this.lastWriteTime = lastWriteTime;
        Category = category;
        Extension = System.IO.Path.GetExtension(path);
        ResourceName = $"EmptyFiles.{category.ToString().ToLowerInvariant()}.empty{Extension}";
    }

    string Extract()
    {
        var categoryName = Category.ToString().ToLowerInvariant();
        var directory = System.IO.Path.Combine(AllFiles.ExtractDirectory, categoryName);
        Directory.CreateDirectory(directory);
        var target = System.IO.Path.Combine(directory, $"empty{Extension}");
        if (!IsIntact(target))
        {
            ExtractTo(directory, target);
        }

        return target;
    }

    // Scopes temp files to this process, so a check for leftovers ignores
    // files another process is still writing.
    static readonly string TempPrefix = $"{Environment.ProcessId}_";

    // Extract via a unique temp file then move into place, so that parallel
    // test processes sharing the temp directory cannot observe or write a
    // partially written file.
    void ExtractTo(string directory, string target)
    {
        var temp = System.IO.Path.Combine(directory, $"{TempPrefix}{Guid.NewGuid():N}.tmp");
        try
        {
            WriteTo(temp);
            Publish(temp, target);
        }
        finally
        {
            if (File.Exists(temp))
            {
                File.Delete(temp);
            }
        }
    }

    void Publish(string temp, string target)
    {
        for (var attempt = 1;; attempt++)
        {
            // Another process published first. Leave its file alone, since replacing it
            // could fail a process that is copying from it.
            if (IsIntact(target))
            {
                return;
            }

            try
            {
                // Only an existing file that is damaged gets overwritten.
                File.Move(temp, target, overwrite: File.Exists(target));
                return;
            }
            catch (Exception exception)
                when (attempt < 10 &&
                      exception is IOException or UnauthorizedAccessException)
            {
                // Another process is publishing, or has the damaged file open to check it.
                Thread.Sleep(attempt * 5);
            }
        }
    }

    bool IsIntact(string target)
    {
        try
        {
            var file = new FileInfo(target);
            return file.Exists &&
                   IsMatch(file);
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException)
        {
            // Being replaced or deleted by another process.
            return false;
        }
    }

    // The timestamp is what separates a file created from this template from a file that
    // happens to have the same content. For example Verify treats an empty file as never
    // matching, so a real snapshot of an empty zip must not be reported as one.
    // The content is what separates it from a file that was changed with the timestamp kept.
    internal bool IsMatch(FileInfo file) =>
        file.LastWriteTimeUtc == LastWriteTimeUtc &&
        HasSameContent(file);

    internal bool HasSameContent(FileInfo file)
    {
        if (!embedded &&
            !File.Exists(path))
        {
            return false;
        }

        using var template = OpenRead();
        if (file.Length != template.Length)
        {
            return false;
        }

        using var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        while (true)
        {
            var expected = template.ReadByte();
            if (expected != stream.ReadByte())
            {
                return false;
            }

            if (expected == -1)
            {
                return true;
            }
        }
    }

    internal void WriteTo(string target)
    {
        using (var template = OpenRead())
        using (var stream = File.Create(target))
        {
            template.CopyTo(stream);
        }

        File.SetLastWriteTimeUtc(target, LastWriteTimeUtc);
    }

    public Stream OpenRead()
    {
        if (!embedded)
        {
            return File.OpenRead(Path);
        }

        var assembly = typeof(EmptyFile).Assembly;
        return assembly.GetManifestResourceStream(ResourceName) ??
               throw new($"Embedded resource not found: {ResourceName}");
    }
}
