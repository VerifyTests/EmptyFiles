public class ContentTypesTests
{
    [Test]
    public async Task TryGetExtension()
    {
        await Assert.That(ContentTypes.TryGetExtension("application/json", out var extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("json");
        await Assert.That(ContentTypes.TryGetExtension("foo/bar+json", out extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("json");
        await Assert.That(ContentTypes.TryGetExtension("text/html; charset=utf-8", out extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("html");
        await Assert.That(ContentTypes.TryGetExtension("foo/bin", out extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("bin");
    }

    [Test]
    [Arguments("application/json ; charset=utf-8")]
    [Arguments(" application/json ")]
    [Arguments("foo/bar+json ; charset=utf-8")]
    public async Task WhitespaceIsIgnored(string mediaType)
    {
        await Assert.That(ContentTypes.TryGetExtension(mediaType, out var extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("json");
        await Assert.That(ContentTypes.IsText(mediaType)).IsTrue();
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("text")]
    [Arguments("text/")]
    [Arguments("text/ ; charset=utf-8")]
    [Arguments("application/foo+")]
    public async Task NoExtension(string? mediaType)
    {
        await Assert.That(ContentTypes.TryGetExtension(mediaType, out var extension)).IsFalse();
        await Assert.That(extension).IsNull();
        await Assert.That(ContentTypes.IsText(mediaType)).IsFalse();
    }

    [Test]
    public async Task EveryTemplateHasMediaType()
    {
        var missing = AllFiles.Files
            // Registered by Tests.RegisterUseFile
            .Where(_ => _.Key != ".usefileext")
            .Where(_ => !ContentTypes.TryGetMediaType(_.Key, out var _))
            .Select(_ => _.Key);
        await Assert.That(missing).IsEmpty();
    }

    [Test]
    [Arguments("jpeg", "image/jpeg")]
    [Arguments("jpg", "image/jpeg")]
    [Arguments(".PDF", "application/pdf")]
    [Arguments("webp", "image/webp")]
    [Arguments("zip", "application/x-zip-compressed")]
    public async Task TryGetMediaType_template(string extension, string expected)
    {
        await Assert.That(ContentTypes.TryGetMediaType(extension, out var media)).IsTrue();
        await Assert.That(media).IsEqualTo(expected);
    }

    // The extension is used in snapshot file names, so must not change when the media type
    // of another extension is added.
    [Test]
    public async Task GzipExtensionIsUnchanged()
    {
        await Assert.That(ContentTypes.TryGetExtension("application/gzip", out var extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("gzip");
    }

    [Test]
    public async Task TryGetMediaType()
    {
        await Assert.That(ContentTypes.TryGetMediaType("json", out var media)).IsTrue();
        await Assert.That(media).IsEqualTo("application/json");
        await Assert.That(ContentTypes.TryGetMediaType("html", out media)).IsTrue();
        await Assert.That(media).IsEqualTo("text/html");
        await Assert.That(ContentTypes.TryGetMediaType("bin", out media)).IsTrue();
        await Assert.That(media).IsEqualTo("application/octet-stream");
    }

    [Test]
    public async Task Heic()
    {
        // The extension must not carry a leading dot, unlike every other mapping.
        await Assert.That(ContentTypes.TryGetExtension("image/heic", out var extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("heic");
        await Assert.That(ContentTypes.TryGetMediaType("heic", out var media)).IsTrue();
        await Assert.That(media).IsEqualTo("image/heic");
        await Assert.That(ContentTypes.TryGetMediaType(".heic", out media)).IsTrue();
        await Assert.That(media).IsEqualTo("image/heic");
    }

    [Test]
    public async Task IsText()
    {
        await Assert.That(ContentTypes.IsText("application/json", out var extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("json");
        await Assert.That(ContentTypes.IsText("text/html; charset=utf-8", out extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("html");
        await Assert.That(ContentTypes.IsText("foo/bar+json", out extension)).IsTrue();
        await Assert.That(extension).IsEqualTo("json");
        await Assert.That(ContentTypes.IsText("foo/bin", out extension)).IsFalse();

        await Assert.That(ContentTypes.IsText("application/json")).IsTrue();
        await Assert.That(ContentTypes.IsText("foo/bar+json")).IsTrue();
        await Assert.That(ContentTypes.IsText("foo/bin")).IsFalse();
    }
}