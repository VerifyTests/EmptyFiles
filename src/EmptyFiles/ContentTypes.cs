namespace EmptyFiles;

public static class ContentTypes
{
    static ContentTypes()
    {
        foreach (var (media, extension) in mediaToExtension)
        {
            extensionToMedia.TryAdd(extension, media);
        }
    }

    // Extensions of the shipped templates that mediaToExtension has no entry for.
    // Only used to find a media type. Adding these to mediaToExtension would change the
    // extension that TryGetExtension returns.
    static Dictionary<string, string> extensionToMedia = new(StringComparer.OrdinalIgnoreCase)
    {
        {"7z", "application/x-7z-compressed"},
        {"7zip", "application/x-7z-compressed"},
        {"avif", "image/avif"},
        {"bz2", "application/x-bzip2"},
        {"bzip2", "application/x-bzip2"},
        {"dds", "image/vnd.ms-dds"},
        {"dib", "image/bmp"},
        {"emf", "image/emf"},
        {"exif", "image/jpeg"},
        {"gpkg", "application/geopackage+sqlite3"},
        {"gz", "application/gzip"},
        {"gzip", "application/gzip"},
        {"heif", "image/heif"},
        {"ico", "image/vnd.microsoft.icon"},
        {"j2c", "image/j2c"},
        {"jfif", "image/jpeg"},
        {"jp2", "image/jp2"},
        {"jpc", "image/j2c"},
        {"jpe", "image/jpeg"},
        {"jpeg", "image/jpeg"},
        {"jxr", "image/jxr"},
        {"kmz", "application/vnd.google-earth.kmz"},
        {"mbtiles", "application/vnd.sqlite3"},
        {"nupkg", "application/zip"},
        {"odp", "application/vnd.oasis.opendocument.presentation"},
        {"ods", "application/vnd.oasis.opendocument.spreadsheet"},
        {"odt", "application/vnd.oasis.opendocument.text"},
        {"pbm", "image/x-portable-bitmap"},
        {"pcx", "image/vnd.zbrush.pcx"},
        {"pdf", "application/pdf"},
        {"pgm", "image/x-portable-graymap"},
        {"pmtiles", "application/vnd.pmtiles"},
        {"ppm", "image/x-portable-pixmap"},
        {"rle", "image/bmp"},
        {"rtf", "application/rtf"},
        {"shp", "application/vnd.shp"},
        {"shx", "application/vnd.shx"},
        {"tar", "application/x-tar"},
        {"tga", "image/x-tga"},
        {"tif", "image/tiff"},
        {"wdp", "image/vnd.ms-photo"},
        {"webp", "image/webp"},
        {"wmp", "image/vnd.ms-photo"},
        {"xz", "application/x-xz"}
    };

    public static bool IsText(string? mediaType) =>
        IsText(mediaType, out _);

    public static bool TryGetMediaType(string extension, [NotNullWhen(true)] out string? mediaType)
    {
        if (extension.StartsWith('.'))
        {
            extension = extension[1..];
        }

        return extensionToMedia.TryGetValue(extension, out mediaType);
    }

    public static bool IsText(string? mediaType, [NotNullWhen(true)] out string? extension)
    {
        if (TryGetExtension(mediaType, out extension))
        {
            if (FileExtensions.IsTextExtension(extension))
            {
                return true;
            }
        }

        extension = null;
        return false;
    }

    public static bool TryGetExtension(string? mediaType, [NotNullWhen(true)] out string? extension)
    {
        if (mediaType == null)
        {
            extension = null;
            return false;
        }

        var indexOf = mediaType.IndexOf(';');
        if(indexOf != -1)
        {
            mediaType = mediaType[..indexOf];
        }

        mediaType = mediaType.Trim();

        if (mediaToExtension.TryGetValue(mediaType, out extension))
        {
            return true;
        }

        var separatorIndex = mediaType.LastIndexOf('+');
        if (separatorIndex == -1)
        {
            separatorIndex = mediaType.LastIndexOf('/');
        }

        // Nothing after the separator, for example "text/", means there is no extension.
        if (separatorIndex == -1 ||
            separatorIndex == mediaType.Length - 1)
        {
            return false;
        }

        extension = mediaType[(separatorIndex + 1)..];
        return true;
    }

    static Dictionary<string, string> mediaToExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        //extra
        {
            "application/graphql", "gql"
        },
        {
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "docx"
        },
        {
            "application/vnd.openxmlformats-officedocument.wordprocessingml.template", "dotx"
        },
        {
            "application/vnd.ms-word.document.macroEnabled.12", "docm"
        },
        {
            "application/vnd.ms-word.template.macroEnabled.12", "dotm"
        },
        {
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"
        },
        {
            "application/vnd.openxmlformats-officedocument.spreadsheetml.template", "xltx"
        },
        {
            "application/vnd.ms-excel.sheet.macroEnabled.12", "xlsm"
        },
        {
            "application/vnd.ms-excel.template.macroEnabled.12", "xltm"
        },
        {
            "application/vnd.ms-excel.addin.macroEnabled.12", "xlam"
        },
        {
            "application/vnd.ms-excel.sheet.binary.macroEnabled.12", "xlsb"
        },
        {
            "application/vnd.openxmlformats-officedocument.presentationml.presentation", "pptx"
        },
        {
            "application/vnd.openxmlformats-officedocument.presentationml.template", "potx"
        },
        {
            "application/vnd.openxmlformats-officedocument.presentationml.slideshow", "ppsx"
        },
        {
            "application/vnd.ms-powerpoint.addin.macroEnabled.12", "ppam"
        },
        {
            "application/vnd.ms-powerpoint.presentation.macroEnabled.12", "pptm"
        },
        {
            "application/vnd.ms-powerpoint.template.macroEnabled.12", "potm"
        },
        {
            "application/vnd.ms-powerpoint.slideshow.macroEnabled.12", "ppsm"
        },

        {
            "application/fsharp-script", "fsx"
        },
        {
            "application/msaccess", "adp"
        },
        {
            "application/msword", "doc"
        },
        {
            "application/octet-stream", "bin"
        },
        {
            "application/onenote", "one"
        },
        {
            "application/postscript", "eps"
        },
        {
            "application/xml", "xml"
        },
        {
            "application/soap+xml", "xml"
        },
        {
            "application/step", "step"
        },
        {
            "application/vnd.ms-excel", "xls"
        },
        {
            "application/vnd.ms-powerpoint", "ppt"
        },
        {
            "application/vnd.ms-works", "wks"
        },
        {
            "application/vnd.visio", "vsd"
        },
        {
            "application/x-director", "dir"
        },
        {
            "application/x-msdos-program", "exe"
        },
        {
            "application/x-shockwave-flash", "swf"
        },
        {
            "application/x-x509-ca-cert", "cer"
        },
        {
            "application/x-zip-compressed", "zip"
        },
        {
            "application/xhtml+xml", "xhtml"
        },
        {
            "application/xrd+xml", "xml"
        },
        {
            "application/json", "json"
        },
        {
            "audio/aac", "aac"
        },
        {
            "audio/aiff", "aiff"
        },
        {
            "audio/basic", "snd"
        },
        {
            "audio/mid", "midi"
        },
        {
            "audio/mp4", "m4a"
        },
        {
            "audio/wav", "wav"
        },
        {
            "audio/x-m4a", "m4a"
        },
        {
            "audio/x-mpegurl", "m3u"
        },
        {
            "audio/x-pn-realaudio", "ra"
        },
        {
            "audio/x-smd", "smd"
        },
        {
            "image/bmp", "bmp"
        },
        {
            "image/heic", "heic"
        },
        {
            "image/heic-sequence", "heics"
        },
        {
            "image/jpeg", "jpg"
        },
        {
            "image/gif", "gif"
        },
        {
            "image/pict", "pic"
        },
        {
            "image/png", "png"
        },
        {
            "image/x-png", "png"
        },
        {
            "image/svg+xml", "svg"
        },
        {
            "image/tiff", "tiff"
        },
        {
            "image/x-macpaint", "mac"
        },
        {
            "image/x-quicktime", "qti"
        },
        {
            "message/rfc822", "eml"
        },
        {
            "text/calendar", "ics"
        },
        {
            "text/html", "html"
        },
        {
            "text/htmx", "htmx"
        },
        {
            "text/javascript", "js"
        },
        {
            "text/plain", "txt"
        },
        {
            "text/scriptlet", "wsc"
        },
        {
            "text/xml", "xml"
        },
        {
            "text/csv", "csv"
        },
        {
            "video/3gpp", "3gp"
        },
        {
            "video/3gpp2", "3gp2"
        },
        {
            "video/mp4", "mp4"
        },
        {
            "video/mpeg", "mpg"
        },
        {
            "video/quicktime", "mov"
        },
        {
            "video/vnd.dlna.mpeg-tts", "m2t"
        },
        {
            "video/x-dv", "dv"
        },
        {
            "video/x-la-asf", "lsf"
        },
        {
            "video/x-ms-asf", "asf"
        },
        {
            "x-world/x-vrml", "xof"
        }
    };
}