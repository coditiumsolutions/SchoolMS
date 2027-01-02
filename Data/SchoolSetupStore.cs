using System.Text.Json;

namespace SchoolMS.Data;

public sealed class SchoolSetupSettings
{
    public string HeaderTitle { get; set; } = "Education Management";
    public string SidebarImageFile { get; set; } = "sidebar-bg.png";
}

public sealed class SchoolSetupStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg"
    };

    private readonly IWebHostEnvironment _env;
    private readonly object _gate = new();

    public SchoolSetupStore(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string FolderPath => Path.Combine(_env.WebRootPath, "schoolsetup");
    public string SettingsPath => Path.Combine(FolderPath, "settings.json");

    public void EnsureReady()
    {
        lock (_gate)
        {
            Directory.CreateDirectory(FolderPath);

            var legacyImage = Path.Combine(_env.WebRootPath, "images", "sidebar-bg.png");
            var currentImage = Path.Combine(FolderPath, "sidebar-bg.png");
            if (File.Exists(legacyImage) && !File.Exists(currentImage))
            {
                File.Move(legacyImage, currentImage);
            }

            if (!File.Exists(SettingsPath))
            {
                WriteSettings(new SchoolSetupSettings());
            }
        }
    }

    public SchoolSetupSettings Get()
    {
        EnsureReady();
        lock (_gate)
        {
            return ReadSettings();
        }
    }

    public string GetSidebarImageUrl()
    {
        var settings = Get();
        var fileName = string.IsNullOrWhiteSpace(settings.SidebarImageFile)
            ? "sidebar-bg.png"
            : Path.GetFileName(settings.SidebarImageFile);
        var filePath = Path.Combine(FolderPath, fileName);
        var version = File.Exists(filePath) ? File.GetLastWriteTimeUtc(filePath).Ticks : 0;
        return $"/schoolsetup/{fileName}?v={version}";
    }

    public void SaveTitle(string? headerTitle)
    {
        EnsureReady();
        lock (_gate)
        {
            var settings = ReadSettings();
            settings.HeaderTitle = string.IsNullOrWhiteSpace(headerTitle)
                ? "Education Management"
                : headerTitle.Trim();
            WriteSettings(settings);
        }
    }

    public void SaveSidebarImage(IFormFile file)
    {
        if (file.Length <= 0)
        {
            throw new InvalidOperationException("Choose an image file to add.");
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            throw new InvalidOperationException("Image must be 5 MB or smaller.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Use a PNG, JPG, WEBP, GIF, or SVG image.");
        }

        EnsureReady();
        lock (_gate)
        {
            var fileName = "sidebar-image" + extension.ToLowerInvariant();
            var destination = Path.Combine(FolderPath, fileName);
            using (var stream = File.Create(destination))
            {
                file.CopyTo(stream);
            }

            var settings = ReadSettings();
            settings.SidebarImageFile = fileName;
            WriteSettings(settings);
        }
    }

    private SchoolSetupSettings ReadSettings()
    {
        if (!File.Exists(SettingsPath))
        {
            return new SchoolSetupSettings();
        }

        var json = File.ReadAllText(SettingsPath);
        return JsonSerializer.Deserialize<SchoolSetupSettings>(json, JsonOptions) ?? new SchoolSetupSettings();
    }

    private void WriteSettings(SchoolSetupSettings settings)
    {
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, JsonOptions));
    }
}
