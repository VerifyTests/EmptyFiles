// Not in parallel, since the checks for leftover temp files would see those of other tests.
[NotInParallel]
public class ExtractionTests
{
    // Uses an extension unique to each test, so that deleting or damaging the extracted file
    // cannot break other target frameworks, which run in parallel and share the directory.
    static EmptyFile NewEmptyFile(string extension)
    {
        var method = typeof(EmptyFile).GetMethod("Embedded", BindingFlags.Static | BindingFlags.NonPublic)!;
        return (EmptyFile) method.Invoke(null, [Category.Image, extension, "EmptyFiles.image.empty.png"])!;
    }

    static string UniqueExtension() =>
        $".{Guid.NewGuid():N}";

    static byte[] TemplateBytes(EmptyFile file)
    {
        using var stream = file.OpenRead();
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task DamagedFileIsRepaired(bool sameLength)
    {
        var extension = UniqueExtension();
        var file = NewEmptyFile(extension);
        var expected = TemplateBytes(file);
        var path = file.Path;
        try
        {
            await Assert.That(File.ReadAllBytes(path).SequenceEqual(expected)).IsTrue();
            File.WriteAllBytes(path, new byte[sameLength ? expected.Length : 3]);
            File.SetLastWriteTime(path, file.LastWriteTime);

            // A new instance, since a process only checks the content on first use.
            await Assert.That(NewEmptyFile(extension).Path).IsEqualTo(path);
            await Assert.That(File.ReadAllBytes(path).SequenceEqual(expected)).IsTrue();
            var leftovers = Directory.GetFiles(Path.GetDirectoryName(path)!, $"{Environment.ProcessId}_*.tmp");
            await Assert.That(leftovers).IsEmpty();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public async Task DeletedFileIsExtractedAgain()
    {
        var file = NewEmptyFile(UniqueExtension());
        var path = file.Path;
        try
        {
            File.Delete(path);
            await Assert.That(File.Exists(file.Path)).IsTrue();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public async Task TimestampDoesNotDependOnWhenExtracted()
    {
        var file = NewEmptyFile(UniqueExtension());
        var path = file.Path;
        try
        {
            await Assert.That(File.GetLastWriteTime(path)).IsEqualTo(AllFiles.Images[".png"].LastWriteTime);
            File.Delete(path);
            await Assert.That(File.GetLastWriteTime(file.Path)).IsEqualTo(AllFiles.Images[".png"].LastWriteTime);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public async Task ParallelExtraction()
    {
        var extension = UniqueExtension();
        var expected = TemplateBytes(NewEmptyFile(extension));
        var path = NewEmptyFile(extension).Path;
        try
        {
            for (var i = 0; i < 20; i++)
            {
                // Alternate between a missing and a damaged file.
                File.Delete(path);
                if (i % 2 == 0)
                {
                    File.WriteAllText(path, "damaged");
                }

                // Separate instances do not share a lock, so they race like separate processes.
                var allMatch = Enumerable.Range(0, 8)
                    .AsParallel()
                    .WithDegreeOfParallelism(8)
                    .Select(_ => NewEmptyFile(extension).Path)
                    .ToList()
                    .All(_ => File.ReadAllBytes(_).SequenceEqual(expected));
                await Assert.That(allMatch).IsTrue();
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public async Task IsEmptyFile_createdFile()
    {
        using var directory = new TempDirectory();
        var path = Path.Combine(directory, "file.png");
        AllFiles.CreateFile(path);
        await Assert.That(AllFiles.IsEmptyFile(path)).IsTrue();
    }

    [Test]
    public async Task IsEmptyFile_changedContentWithSameTimestamp()
    {
        using var directory = new TempDirectory();
        var path = Path.Combine(directory, "file.png");
        AllFiles.CreateFile(path);
        var timestamp = File.GetLastWriteTime(path);
        var bytes = File.ReadAllBytes(path);

        bytes[bytes.Length - 1]++;
        File.WriteAllBytes(path, bytes);
        File.SetLastWriteTime(path, timestamp);
        await Assert.That(AllFiles.IsEmptyFile(path)).IsFalse();

        File.WriteAllText(path, "content");
        File.SetLastWriteTime(path, timestamp);
        await Assert.That(AllFiles.IsEmptyFile(path)).IsFalse();
    }

    // Verify treats an empty file as never matching. So a real snapshot that happens to have
    // the same content as a template, for example an empty zip, must not be seen as one.
    [Test]
    [Arguments("zip")]
    [Arguments("bin")]
    public async Task IsEmptyFile_sameContentNotCreatedFromTemplate(string extension)
    {
        using var directory = new TempDirectory();
        var path = Path.Combine(directory, $"file.{extension}");
        File.WriteAllBytes(path, File.ReadAllBytes(AllFiles.GetPathFor(extension)));
        await Assert.That(AllFiles.IsEmptyFile(path)).IsFalse();
    }

    [Test]
    public async Task CreateFile_unknownExtensionLeavesNoDirectory()
    {
        using var directory = new TempDirectory();
        var child = Path.Combine(directory, "child");
        Assert.ThrowsExactly<Exception>(() => AllFiles.CreateFile(Path.Combine(child, "file.unknownextension")));
        await Assert.That(Directory.Exists(child)).IsFalse();
    }

    // rtf is both a text extension and a template, and an empty file is not valid rtf.
    [Test]
    public async Task TemplateIsPreferredOverEmptyText()
    {
        using var directory = new TempDirectory();
        var path = Path.Combine(directory, "file.rtf");
        await Assert.That(AllFiles.TryCreateFile(path, useEmptyStringForTextFiles: true)).IsTrue();
        await Assert.That(File.ReadAllText(path)).IsEqualTo(@"{\rtf}");

        File.Delete(path);
        AllFiles.CreateFile(path, useEmptyStringForTextFiles: true);
        await Assert.That(File.ReadAllText(path)).IsEqualTo(@"{\rtf}");
    }
}
