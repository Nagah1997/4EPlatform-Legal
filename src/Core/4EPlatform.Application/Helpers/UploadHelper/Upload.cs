using System.IO.Compression;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace UploadHelper.Helpers
{
    /// <summary>
    /// Hardened upload helper (fix for BOG-DEWANREPOS-SC-01). Public signatures are unchanged.
    /// What changed:
    ///  - Folder names are cleaned segment by segment (forbidden characters removed, ".." rejected)
    ///    and the final path must stay under wwwroot/Uploads.
    ///  - Extension must be in the allow-list AND the file content (magic bytes) must match that extension.
    ///  - The client Content-Type is never trusted.
    ///  - Stored names are random GUIDs written with FileMode.CreateNew (no overwrite, not guessable).
    ///    The original file name must be kept in the database, not on disk.
    ///  - The same size limit applies to every entry point.
    ///  - UploadImage accepts images only.
    ///  - Settings can come from appsettings*.json AND environment variables (FileSettings__MaxFileSizeMB, ...).
    /// </summary>
    public static class Upload
    {
        private const long DefaultMaxFileSizeMb = 200;
        private const string UploadsFolder = "Uploads";
        private const int MaxFolderSegmentLength = 100;

        // Only extensions we can verify by content. Anything else is rejected even if appsettings lists it
        // (this removes octet-stream, html, svg, aspx and similar types).
        // To allow a new type: add it here AND add a rule in MatchesContent.
        private static readonly HashSet<string> VerifiableExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp",
            ".pdf", ".doc", ".xls", ".docx", ".xlsx", ".pptx", ".txt",
            ".ttf", ".otf",
            ".mp3", ".wav", ".m4a", ".ogg", ".webm", ".aac"
        };

        // UploadImage accepts these only, independent of FileSettings:AllowedFileExtensions.
        private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"
        };

        private static readonly string[] DefaultExtensions =
            { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx", ".xlsx", ".txt" };

        private static readonly char[] ForbiddenNameChars = "<>:\"/\\|?*".ToCharArray();

        // UTF-16LE "_VBA_PROJECT": name of the VBA project entry inside old binary Office (OLE2) files.
        private static readonly byte[] VbaProjectMarker = Encoding.Unicode.GetBytes("_VBA_PROJECT");

        private static readonly StringComparison PathComparison =
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        private static readonly Lazy<IConfiguration> Configuration = new(BuildConfiguration);
        private static readonly Lazy<HashSet<string>> AllowedExtensions = new(LoadAllowedExtensions);
        private static readonly Lazy<long> MaxFileSize = new(LoadMaxFileSize);
        private static readonly Lazy<string[]> AllowedReferencePrefixes = new(LoadAllowedReferencePrefixes);

        // FileSettings:MaxFileSizeMB in appsettings (default 200, capped at 2048)
        private static long MaxFileSizeBytes => MaxFileSize.Value;

        private static IConfiguration BuildConfiguration()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                      ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
                      ?? "Production";

            return new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{env}.json", optional: true)
                .AddEnvironmentVariables() // so K3s/Docker settings (FileSettings__MaxFileSizeMB) are honoured
                .Build();
        }

        private static long LoadMaxFileSize()
        {
            var mb = Configuration.Value.GetValue<long?>("FileSettings:MaxFileSizeMB") ?? DefaultMaxFileSizeMb;
            return Math.Clamp(mb, 1L, 2048L) * 1024L * 1024L;
        }

        private static HashSet<string> LoadAllowedExtensions()
        {
            var configured = Configuration.Value.GetSection("FileSettings:AllowedFileExtensions").Get<string[]>();
            var source = configured is { Length: > 0 } ? configured : DefaultExtensions;

            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in source)
            {
                if (string.IsNullOrWhiteSpace(item)) continue;
                var ext = item.Trim().ToLowerInvariant();
                if (ext[0] != '.') ext = "." + ext;
                if (VerifiableExtensions.Contains(ext)) result.Add(ext);
            }
            return result;
        }

        // Relative file references accepted by IsSafeFileReference must start with one of these.
        // Default: wwwroot/Uploads/. Add more with FileSettings:AllowedReferencePrefixes if you store other paths.
        private static string[] LoadAllowedReferencePrefixes()
        {
            var configured = Configuration.Value.GetSection("FileSettings:AllowedReferencePrefixes").Get<string[]>();
            var source = configured is { Length: > 0 } ? configured : new[] { $"wwwroot/{UploadsFolder}/" };

            return source
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Trim().Replace('\\', '/').TrimStart('/'))
                .Select(p => p.EndsWith('/') ? p : p + "/")
                .ToArray();
        }

        // ------------------------------------------------------------------
        // Public API (same signatures as before)
        // ------------------------------------------------------------------

        public static Task<string> UploadFileSmartAsync(IFormFile file, IWebHostEnvironment hosting, string folderName = "General")
            => SaveFormFileAsync(file, hosting, new[] { folderName });

        public static Task<string> UploadFiles(IFormFile file, IWebHostEnvironment hosting, string pathName, string property)
            => SaveFormFileAsync(file, hosting, new[] { property, pathName });

        public static Task<string> UploadFiles(IFormFile file, IWebHostEnvironment hosting, string pathName)
            => SaveFormFileAsync(file, hosting, new[] { pathName });

        /// <summary>Images only (jpg, jpeg, png, gif, bmp, webp). Content is verified like every other upload.</summary>
        public static Task<string> UploadImage(IFormFile file, IWebHostEnvironment hosting, string pathName)
            => SaveFormFileAsync(file, hosting, new[] { pathName }, ImageExtensions,
                                 "Only image files are allowed when upload fileImage. ");

        public static async Task<string> UploadBase64FileAsync(
            string fileBase64,
            string fileName,
            IWebHostEnvironment hosting,
            string folderName = "General")
        {
            if (string.IsNullOrWhiteSpace(fileBase64))
                throw new InvalidOperationException("TheFileIsEmpty");

            var ext = GetAllowedExtension(fileName);

            // strip "data:image/png;base64," prefix if present
            var comma = fileBase64.IndexOf(',');
            if (comma >= 0) fileBase64 = fileBase64[(comma + 1)..];

            // reject oversized payloads before decoding (base64 is ~4/3 of the binary size)
            if (fileBase64.Length > MaxFileSizeBytes / 3 * 4 + 4)
                throw new InvalidOperationException("FileSizeIsTooLarge");

            byte[] bytes;
            try { bytes = Convert.FromBase64String(fileBase64); }
            catch (FormatException) { throw new InvalidOperationException("InvalidBase64String"); }

            return await SaveBytesAsync(bytes, ext, hosting, new[] { folderName }, CancellationToken.None);
        }

        /// <summary>Saves server-generated bytes (e.g. a generated PDF). Name is a GUID, not a timestamp.</summary>
        public static async Task<string> UploadBytesAsync(
            byte[] fileBytes,
            string extension,
            IWebHostEnvironment hosting,
            string folderName = "General",
            CancellationToken cancellationToken = default)
        {
            var ext = NormalizeAllowedExtension(extension);
            return await SaveBytesAsync(fileBytes, ext, hosting, new[] { folderName }, cancellationToken);
        }

        /// <summary>
        /// Deletes a file under wwwroot/Uploads. Never throws.
        /// NOTE: this only confines deletion to the Uploads folder. Callers must make sure the path
        /// belongs to the record being edited/deleted (never a path that came from the client).
        /// </summary>
        public static void DeleteFile(string? relativePath, IWebHostEnvironment hosting)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || string.IsNullOrWhiteSpace(hosting.WebRootPath))
                return;

            try
            {
                var relative = relativePath.Replace('\\', '/').TrimStart('/');
                if (relative.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
                    relative = relative.Substring("wwwroot/".Length);

                var fullPath = Path.GetFullPath(Path.Combine(hosting.WebRootPath, relative));
                var uploadsRoot = Path.GetFullPath(Path.Combine(hosting.WebRootPath, UploadsFolder))
                                  .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

                if (!fullPath.StartsWith(uploadsRoot, PathComparison))
                    return;

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                // Best-effort cleanup: a leftover file must never break the business flow.
            }
        }

        /// <summary>
        /// Validates a file reference (relative path or URL) that came from a client and is about to be stored as-is.
        /// PARTIAL mitigation only: it blocks traversal ("..", also when encoded), backslashes, control characters,
        /// "//host", non-http(s) schemes (javascript:, data:, file:, drive letters) and rooted paths such as
        /// "/etc/passwd" (relative references must start with an allowed prefix, default "wwwroot/Uploads/").
        /// It can NOT tell whether the file belongs to the record being edited, so prefer accepting real uploads only.
        /// Optional appsettings:
        ///   FileSettings:AllowedReferenceHosts    = [ "files.internal.example" ]  (restrict absolute URLs to these hosts)
        ///   FileSettings:AllowedReferencePrefixes = [ "wwwroot/Uploads/", "Uploads/" ]
        /// </summary>
        public static bool IsSafeFileReference(string? reference)
        {
            if (string.IsNullOrWhiteSpace(reference) || reference.Length > 2048) return false;
            if (reference.StartsWith("//", StringComparison.Ordinal)) return false;

            var probe = reference;
            for (var i = 0; i < 4; i++)
            {
                if (HasUnsafeSequence(probe)) return false;
                var next = Uri.UnescapeDataString(probe);
                if (next == probe) break;
                probe = next;
            }
            if (HasUnsafeSequence(probe)) return false;

            if (!reference.StartsWith('/') && Uri.TryCreate(reference, UriKind.Absolute, out var uri))
            {
                if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) return false;

                var hosts = Configuration.Value.GetSection("FileSettings:AllowedReferenceHosts").Get<string[]>();
                return hosts is not { Length: > 0 }
                       || Array.Exists(hosts, h => string.Equals(h, uri.Host, StringComparison.OrdinalIgnoreCase));
            }

            // Relative reference: no "scheme:" / drive letter, and it must start with a known upload prefix.
            // (A leading "/" is ignored on purpose, so "/etc/passwd" does not match any prefix.)
            if (probe.Contains(':')) return false;

            var relative = probe.TrimStart('/');
            return Array.Exists(AllowedReferencePrefixes.Value,
                                prefix => relative.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        }

        private static bool HasUnsafeSequence(string s)
        {
            foreach (var c in s)
                if (char.IsControl(c) || c == '\\') return true;

            foreach (var segment in s.Split('/'))
                if (segment.Trim() == "..") return true;

            return false;
        }

        /// <summary>
        /// Builds D{Day}M{Month}Y{Year}{name}. The name part is cleaned (no separators, no forbidden
        /// characters) and limited to 100 characters. Do NOT use it to build stored file names any more:
        /// stored names are GUIDs, the original name belongs in the database.
        /// </summary>
        public static string GetFileName(string? FileName)
        {
            var now = DateTime.Now;
            var name = CleanSegment(Path.GetFileNameWithoutExtension(FileName ?? string.Empty));
            return $"D{now.Day}M{now.Month}Y{now.Year}{name}";
        }

        // ------------------------------------------------------------------
        // Core
        // ------------------------------------------------------------------

        private static async Task<string> SaveFormFileAsync(
            IFormFile? file,
            IWebHostEnvironment hosting,
            string?[] folderParts,
            ISet<string>? onlyExtensions = null,
            string notAllowedMessage = "FileTypeIsNotAllowed",
            CancellationToken ct = default)
        {
            if (file is null || file.Length == 0)
                throw new InvalidOperationException("TheFileIsEmpty");

            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("FileSizeIsTooLarge");

            var ext = onlyExtensions is null
                ? GetAllowedExtension(file.FileName)
                : NormalizeExtension(Path.GetExtension(file.FileName ?? string.Empty), onlyExtensions, notAllowedMessage);

            await using var raw = file.OpenReadStream();
            if (raw.CanSeek)
                return await SaveStreamAsync(raw, ext, hosting, folderParts, ct);

            await using var buffered = new MemoryStream();
            await raw.CopyToAsync(buffered, ct);
            if (buffered.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("FileSizeIsTooLarge");
            buffered.Position = 0;
            return await SaveStreamAsync(buffered, ext, hosting, folderParts, ct);
        }

        private static async Task<string> SaveBytesAsync(byte[]? bytes, string ext, IWebHostEnvironment hosting, string?[] folderParts, CancellationToken ct)
        {
            if (bytes is null || bytes.Length == 0)
                throw new InvalidOperationException("TheFileIsEmpty");

            if (bytes.LongLength > MaxFileSizeBytes)
                throw new InvalidOperationException("FileSizeIsTooLarge");

            await using var ms = new MemoryStream(bytes, writable: false);
            return await SaveStreamAsync(ms, ext, hosting, folderParts, ct);
        }

        private static async Task<string> SaveStreamAsync(Stream content, string ext, IWebHostEnvironment hosting, string?[] folderParts, CancellationToken ct)
        {
            var (directory, relativeFolder) = ResolveFolder(hosting, folderParts); // fails early on bad folder
            await VerifyContentAsync(content, ext, ct);                            // magic bytes must match extension

            Directory.CreateDirectory(directory);

            var storedName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(directory, storedName);

            // CreateNew: never overwrite an existing file
            await using (var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                await content.CopyToAsync(fs, ct);
            }

            return $"{relativeFolder}/{storedName}";
        }

        // ------------------------------------------------------------------
        // Extension + folder validation
        // ------------------------------------------------------------------

        private static string GetAllowedExtension(string? fileName)
            => NormalizeAllowedExtension(Path.GetExtension(fileName ?? string.Empty));

        private static string NormalizeAllowedExtension(string? extension)
            => NormalizeExtension(extension, AllowedExtensions.Value);

        private static string NormalizeExtension(string? extension, ISet<string> allowed, string errorMessage = "FileTypeIsNotAllowed")
        {
            var ext = (extension ?? string.Empty).Trim().ToLowerInvariant();
            if (ext.Length > 0 && ext[0] != '.') ext = "." + ext;

            if (ext.Length == 0 || !allowed.Contains(ext))
                throw new InvalidOperationException(errorMessage);

            return ext;
        }

        /// <summary>
        /// Builds the target folder from cleaned segments. Forbidden characters are removed (so a display name
        /// like "a:b?" still works), a ".." segment is rejected, and the final path must stay inside wwwroot/Uploads.
        /// A "/" inside a name creates nested folders, still under Uploads.
        /// </summary>
        private static (string FullDirectory, string RelativeFolder) ResolveFolder(IWebHostEnvironment hosting, string?[] parts)
        {
            if (string.IsNullOrWhiteSpace(hosting.WebRootPath))
                throw new InvalidOperationException("WebRootNotConfigured");

            var segments = new List<string>();
            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part)) continue;

                foreach (var raw in part.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
                {
                    var trimmed = raw.Trim();
                    if (trimmed == "..")
                        throw new InvalidOperationException("InvalidFolderName"); // traversal attempt

                    var segment = CleanSegment(trimmed);
                    if (segment.Length == 0) continue; // ".", "..." or only forbidden characters

                    segments.Add(segment);
                }
            }

            if (segments.Count == 0) segments.Add("General");

            var uploadsRoot = Path.GetFullPath(Path.Combine(hosting.WebRootPath, UploadsFolder));
            var fullDirectory = Path.GetFullPath(Path.Combine(uploadsRoot, Path.Combine(segments.ToArray())));
            var rootWithSeparator = uploadsRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            // defence in depth: even if a segment slipped through, the result must stay under Uploads
            if (!fullDirectory.StartsWith(rootWithSeparator, PathComparison))
                throw new InvalidOperationException("InvalidFolderName");

            return (fullDirectory, $"wwwroot/{UploadsFolder}/{string.Join('/', segments)}");
        }

        /// <summary>Removes control and forbidden characters, limits the length, strips trailing dots/spaces (Windows ignores them).</summary>
        private static string CleanSegment(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            var sb = new StringBuilder(value.Length);
            foreach (var c in value)
            {
                if (char.IsControl(c) || Array.IndexOf(ForbiddenNameChars, c) >= 0) continue;
                sb.Append(c);
            }

            var cleaned = sb.ToString().Trim();
            if (cleaned.Length > MaxFolderSegmentLength)
                cleaned = cleaned.Substring(0, MaxFolderSegmentLength);

            return cleaned.TrimEnd('.', ' ');
        }

        // ------------------------------------------------------------------
        // Content verification (magic bytes)
        // ------------------------------------------------------------------

        private static async Task VerifyContentAsync(Stream stream, string ext, CancellationToken ct)
        {
            var buffer = new byte[8192];
            stream.Position = 0;

            var total = 0;
            while (total < buffer.Length)
            {
                var n = await stream.ReadAsync(buffer.AsMemory(total, buffer.Length - total), ct);
                if (n == 0) break;
                total += n;
            }
            stream.Position = 0;

            if (!MatchesContent(buffer, total, stream, ext))
                throw new InvalidOperationException("FileTypeIsNotAllowed");

            // Old binary Office files can carry macros. Best-effort check: reject when the VBA project
            // entry is present. (Not bullet-proof: prefer not allowing .doc/.xls at all if you can.)
            if ((ext is ".doc" or ".xls") && await ContainsVbaProjectAsync(stream, ct))
                throw new InvalidOperationException("FileTypeIsNotAllowed");
        }

        private static bool MatchesContent(byte[] buffer, int length, Stream stream, string ext)
        {
            ReadOnlySpan<byte> h = buffer.AsSpan(0, length);

            return ext switch
            {
                ".jpg" or ".jpeg" => Starts(h, 0xFF, 0xD8, 0xFF),
                ".png" => Starts(h, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A),
                ".gif" => StartsWithAscii(h, "GIF87a") || StartsWithAscii(h, "GIF89a"),
                ".bmp" => StartsWithAscii(h, "BM"),
                ".webp" => StartsWithAscii(h, "RIFF") && StartsWithAscii(h, "WEBP", 8),
                ".pdf" => ContainsAscii(h, "%PDF-", 1024),
                ".doc" or ".xls" => Starts(h, 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1),
                ".docx" => Starts(h, 0x50, 0x4B, 0x03, 0x04) && IsOoxml(stream, "word/document.xml"),
                ".xlsx" => Starts(h, 0x50, 0x4B, 0x03, 0x04) && IsOoxml(stream, "xl/workbook.xml"),
                ".pptx" => Starts(h, 0x50, 0x4B, 0x03, 0x04) && IsOoxml(stream, "ppt/presentation.xml"),
                // text: no NUL bytes, or a UTF-16 byte order mark (Notepad "Unicode" files)
                ".txt" => Starts(h, 0xFF, 0xFE) || Starts(h, 0xFE, 0xFF) || !h.Contains((byte)0),
                ".ttf" => Starts(h, 0x00, 0x01, 0x00, 0x00) || StartsWithAscii(h, "true"),
                ".otf" => StartsWithAscii(h, "OTTO"),
                ".mp3" => StartsWithAscii(h, "ID3") || IsMpegAudioFrame(h),
                ".wav" => StartsWithAscii(h, "RIFF") && StartsWithAscii(h, "WAVE", 8),
                ".m4a" => StartsWithAscii(h, "ftyp", 4),
                ".ogg" => StartsWithAscii(h, "OggS"),
                ".webm" => Starts(h, 0x1A, 0x45, 0xDF, 0xA3) && ContainsAscii(h, "webm", 64),
                ".aac" => IsAdtsFrame(h) || StartsWithAscii(h, "ID3") || StartsWithAscii(h, "ftyp", 4),
                _ => false
            };
        }

        private static bool IsMpegAudioFrame(ReadOnlySpan<byte> h)
            => h.Length >= 2 && h[0] == 0xFF && (h[1] & 0xE0) == 0xE0;

        private static bool IsAdtsFrame(ReadOnlySpan<byte> h)
            => h.Length >= 2 && h[0] == 0xFF && (h[1] & 0xF6) == 0xF0;

        private static bool Starts(ReadOnlySpan<byte> h, params byte[] prefix)
            => h.StartsWith(prefix);

        private static bool StartsWithAscii(ReadOnlySpan<byte> h, string text, int offset = 0)
        {
            if (h.Length < offset + text.Length) return false;
            for (var i = 0; i < text.Length; i++)
                if (h[offset + i] != (byte)text[i]) return false;
            return true;
        }

        private static bool ContainsAscii(ReadOnlySpan<byte> h, string text, int searchWindow)
        {
            var last = Math.Min(h.Length, searchWindow) - text.Length;
            for (var i = 0; i <= last; i++)
                if (StartsWithAscii(h, text, i)) return true;
            return false;
        }

        /// <summary>docx/xlsx/pptx are ZIP files: check the Office structure and reject macro containers.</summary>
        private static bool IsOoxml(Stream stream, string mainPart)
        {
            try
            {
                stream.Position = 0;
                using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);

                var hasContentTypes = false;
                var hasMainPart = false;
                foreach (var entry in zip.Entries)
                {
                    if (entry.FullName.Equals("[Content_Types].xml", StringComparison.OrdinalIgnoreCase))
                        hasContentTypes = true;
                    else if (entry.FullName.Equals(mainPart, StringComparison.OrdinalIgnoreCase))
                        hasMainPart = true;
                    else if (entry.FullName.EndsWith("vbaProject.bin", StringComparison.OrdinalIgnoreCase))
                        return false;
                }
                return hasContentTypes && hasMainPart;
            }
            catch (InvalidDataException)
            {
                return false;
            }
            finally
            {
                stream.Position = 0;
            }
        }

        /// <summary>Streams through the file looking for the UTF-16 "_VBA_PROJECT" marker (handles chunk boundaries).</summary>
        private static async Task<bool> ContainsVbaProjectAsync(Stream stream, CancellationToken ct)
        {
            const int chunk = 81920;
            var buffer = new byte[chunk + VbaProjectMarker.Length];
            var carry = 0;

            stream.Position = 0;
            try
            {
                int read;
                while ((read = await stream.ReadAsync(buffer.AsMemory(carry, chunk), ct)) > 0)
                {
                    var length = carry + read;
                    if (ContainsMarker(buffer, length))
                        return true;

                    // keep the tail so a marker split across two chunks is still found
                    carry = Math.Min(VbaProjectMarker.Length - 1, length);
                    Buffer.BlockCopy(buffer, length - carry, buffer, 0, carry);
                }
                return false;
            }
            finally
            {
                stream.Position = 0;
            }
        }

        // Kept separate and synchronous: Span locals cannot be declared inside async methods (before C# 13).
        private static bool ContainsMarker(byte[] buffer, int length)
            => buffer.AsSpan(0, length).IndexOf(new ReadOnlySpan<byte>(VbaProjectMarker)) >= 0;
    }
}