namespace OnlineStore.Helpers;

public static class ProductImageStorage
{
    public const string ProductsFolder = "images/products";
    public const string PlaceholderPath = "/images/placeholder.jpg";
    public const int MaxImagesPerProduct = 8;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    public static async Task<string?> SaveAsync(IFormFile file, IWebHostEnvironment environment, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
            return null;

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            return null;

        var folder = Path.Combine(environment.WebRootPath, "images", "products");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var physicalPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(physicalPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return $"/{ProductsFolder}/{fileName}";
    }

    public static void DeleteIfLocal(string? imageUrl, IWebHostEnvironment environment)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return;

        if (!imageUrl.StartsWith($"/{ProductsFolder}/", StringComparison.OrdinalIgnoreCase))
            return;

        var relative = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var physicalPath = Path.Combine(environment.WebRootPath, relative);

        if (File.Exists(physicalPath))
            File.Delete(physicalPath);
    }
}
