using Microsoft.AspNetCore.Hosting;
using PetLife.Application.Interfaces.Services;

namespace PetLife.Infrastructure.Services;

/// <summary>
/// Saves images to wwwroot/uploads. Swap for Supabase Storage SDK when ready.
/// </summary>
public class LocalImageService : IImageService
{
    private readonly IWebHostEnvironment _env;

    public LocalImageService(IWebHostEnvironment env) => _env = env;

    public async Task<string> UploadImageAsync(Stream imageStream, string folderName, string fileName)
    {
        var uploadsRoot = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", folderName);
        Directory.CreateDirectory(uploadsRoot);

        var filePath = Path.Combine(uploadsRoot, fileName);
        await using var fs = new FileStream(filePath, FileMode.Create);
        await imageStream.CopyToAsync(fs);

        // Return a relative URL
        return $"/uploads/{folderName}/{fileName}";
    }

    public Task DeleteImageAsync(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return Task.CompletedTask;
        var filePath = Path.Combine(_env.WebRootPath ?? "wwwroot", imageUrl.TrimStart('/'));
        if (File.Exists(filePath)) File.Delete(filePath);
        return Task.CompletedTask;
    }
}
