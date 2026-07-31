namespace OnlineStore.Helpers;

public static class ProductImageStorage
{
    public const string ProductsFolder = "images/products";
    public const string CategoriesFolder = "images/categories";
    public const string PlaceholderPath = "/images/placeholder.jpg";
    public const int MaxImagesPerProduct = 8;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    public static Task<string?> SaveAsync(
        IFormFile file,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken = default) =>
        SaveAsync(file, environment, ProductsFolder, cancellationToken);

    public static Task<string?> SaveCategoryAsync(
        IFormFile file,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken = default) =>
        SaveAsync(file, environment, CategoriesFolder, cancellationToken);

    public static async Task<string?> SaveAsync(
        IFormFile file,
        IWebHostEnvironment environment,
        string relativeFolder,
        CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
            return null;

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            return null;

        var folderParts = relativeFolder.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var folder = Path.Combine([environment.WebRootPath, .. folderParts]);
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var physicalPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(physicalPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return $"/{relativeFolder.Trim('/')}/{fileName}";
    }

    public static void DeleteIfLocal(string? imageUrl, IWebHostEnvironment environment)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return;

        var isProduct = imageUrl.StartsWith($"/{ProductsFolder}/", StringComparison.OrdinalIgnoreCase);
        var isCategory = imageUrl.StartsWith($"/{CategoriesFolder}/", StringComparison.OrdinalIgnoreCase);
        if (!isProduct && !isCategory)
            return;

        var relative = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var physicalPath = Path.Combine(environment.WebRootPath, relative);

        if (File.Exists(physicalPath))
            File.Delete(physicalPath);
    }

    public static bool IsValidImage(IFormFile? file)
    {
        if (file is null || file.Length <= 0)
            return false;

        var extension = Path.GetExtension(file.FileName);
        return !string.IsNullOrWhiteSpace(extension) && AllowedExtensions.Contains(extension);
    }
}
