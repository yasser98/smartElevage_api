namespace smartElevage_api.Services;

public class FileUploadService(IWebHostEnvironment env, IConfiguration config)
{
    private readonly string _uploadPath =
        Path.Combine(env.ContentRootPath, "Uploads");

    public async Task<string> SaveFileAsync(IFormFile file)
    {
        Directory.CreateDirectory(_uploadPath);

        var ext = Path.GetExtension(file.FileName).ToLower();
        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(_uploadPath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var baseUrl = config["App:BaseUrl"] ?? "http://localhost:5000";
        return $"{baseUrl}/uploads/{fileName}";
    }

    public void DeleteFile(string fileUrl)
    {
        var fileName = Path.GetFileName(fileUrl);
        var filePath = Path.Combine(_uploadPath, fileName);
        if (File.Exists(filePath))
            File.Delete(filePath);
    }
}