// Guards against making a template so small that it can no longer be opened.
// heic and heif are left out: neither has ever contained an image.
public class TemplateTests
{
#if NETFRAMEWORK

    // Limited to the codecs that are part of Windows. Others, for example webp, are optional.
    [Test]
    [Arguments(".bmp")]
    [Arguments(".dds")]
    [Arguments(".dib")]
    [Arguments(".exif")]
    [Arguments(".gif")]
    [Arguments(".ico")]
    [Arguments(".jfif")]
    [Arguments(".jpe")]
    [Arguments(".jpeg")]
    [Arguments(".jpg")]
    [Arguments(".jxr")]
    [Arguments(".png")]
    [Arguments(".rle")]
    [Arguments(".tif")]
    [Arguments(".tiff")]
    [Arguments(".wdp")]
    [Arguments(".wmp")]
    public async Task ImageCanBeDecoded(string extension)
    {
        using var stream = AllFiles.Images[extension].OpenRead();
        var decoder = System.Windows.Media.Imaging.BitmapDecoder.Create(
            stream,
            System.Windows.Media.Imaging.BitmapCreateOptions.None,
            System.Windows.Media.Imaging.BitmapCacheOption.OnLoad);
        var frame = decoder.Frames[0];
        await Assert.That(frame.PixelWidth).IsEqualTo(1);
        await Assert.That(frame.PixelHeight).IsEqualTo(1);

        // Throws if the pixel data is missing or damaged.
        frame.CopyPixels(new byte[64], 64, 0);
    }

    [Test]
    public async Task MetafileCanBeLoaded()
    {
        using var stream = AllFiles.Images[".emf"].OpenRead();
        using var metafile = new System.Drawing.Imaging.Metafile(stream);
        await Assert.That(metafile.Width).IsGreaterThan(0);
    }

#endif

    // There is no decoder to rely on for these, so check that the marker or box that
    // precedes the image data exists, and is followed by some data.
    [Test]
    // Start of data
    [Arguments(".j2c", new byte[] {0xFF, 0x93})]
    [Arguments(".jpc", new byte[] {0xFF, 0x93})]
    [Arguments(".jp2", new byte[] {0xFF, 0x93})]
    // "mdat"
    [Arguments(".avif", new byte[] {0x6D, 0x64, 0x61, 0x74})]
    // "VP8L"
    [Arguments(".webp", new byte[] {0x56, 0x50, 0x38, 0x4C})]
    public async Task ImageHasData(string extension, byte[] marker)
    {
        using var stream = AllFiles.Images[extension].OpenRead();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);
        var bytes = memory.ToArray();

        var index = Enumerable.Range(0, bytes.Length)
            .Where(_ => bytes.Skip(_).Take(marker.Length).SequenceEqual(marker))
            .DefaultIfEmpty(-1)
            .First();
        await Assert.That(index).IsGreaterThan(-1);
        await Assert.That(bytes.Length).IsGreaterThan(index + marker.Length);
    }

    // A git line ending conversion once turned the CR LF in the signature into LF.
    [Test]
    public async Task Jp2Signature()
    {
        using var stream = AllFiles.Images[".jp2"].OpenRead();
        using var reader = new BinaryReader(stream);
        byte[] expected = [0, 0, 0, 0x0C, 0x6A, 0x50, 0x20, 0x20, 0x0D, 0x0A, 0x87, 0x0A];
        await Assert.That(reader.ReadBytes(expected.Length).SequenceEqual(expected)).IsTrue();
    }
}
