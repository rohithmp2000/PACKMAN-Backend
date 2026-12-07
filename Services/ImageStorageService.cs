namespace PackmanOrderApi.Services;

public class ImageStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;

    public ImageStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveImageAsync(IFormFile file, string subfolder)
    {
        if (file.Length == 0)
        {
            throw new ArgumentException("Uploaded image file is empty.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new ArgumentException("Image size cannot exceed 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Invalid image format. Allowed formats: jpg, jpeg, png, webp, gif, svg.");
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var targetDir = Path.Combine(webRoot, "uploads", subfolder);
        Directory.CreateDirectory(targetDir);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{subfolder}/{fileName}";
    }

    public async Task<string> SaveBase64ImageAsync(string base64Input, string? originalFileName, string subfolder)
    {
        if (string.IsNullOrWhiteSpace(base64Input))
        {
            throw new ArgumentException("Image data is empty.");
        }

        string base64Payload = base64Input.Trim();
        string? detectedExt = null;

        // Handle data URI prefix e.g. data:image/png;base64,...
        if (base64Payload.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            var commaIndex = base64Payload.IndexOf(',');
            if (commaIndex < 0)
            {
                throw new ArgumentException("Invalid base64 image data.");
            }

            var meta = base64Payload[..commaIndex].ToLowerInvariant();
            base64Payload = base64Payload[(commaIndex + 1)..];

            if (meta.Contains("image/png")) detectedExt = ".png";
            else if (meta.Contains("image/jpeg") || meta.Contains("image/jpg")) detectedExt = ".jpg";
            else if (meta.Contains("image/webp")) detectedExt = ".webp";
            else if (meta.Contains("image/gif")) detectedExt = ".gif";
            else if (meta.Contains("image/svg+xml")) detectedExt = ".svg";
        }

        var extension = !string.IsNullOrWhiteSpace(originalFileName)
            ? Path.GetExtension(originalFileName)
            : detectedExt ?? ".png";

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Invalid image format. Allowed formats: jpg, jpeg, png, webp, gif, svg.");
        }

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(base64Payload);
        }
        catch (FormatException)
        {
            throw new ArgumentException("Invalid base64 image encoding.");
        }

        if (bytes.Length == 0)
        {
            throw new ArgumentException("Uploaded image is empty.");
        }

        if (bytes.Length > MaxFileSizeBytes)
        {
            throw new ArgumentException("Image size cannot exceed 5 MB.");
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var targetDir = Path.Combine(webRoot, "uploads", subfolder);
        Directory.CreateDirectory(targetDir);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, fileName);

        await File.WriteAllBytesAsync(fullPath, bytes);
        return $"/uploads/{subfolder}/{fileName}";
    }

    public void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(webRoot, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
