using GLMS.Web.Models;

namespace GLMS.Web.Services;

public class FileService
{
    public async Task<string> SavePdfAsync(IFormFile file, string webRootPath)
    {
        if (file == null || file.Length == 0)
            throw new Exception("No file uploaded.");

        if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
            throw new Exception("Only PDF files are allowed.");

        var uploadsFolder = Path.Combine(webRootPath, "agreements");

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}.pdf";

        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using var stream = new FileStream(filePath, FileMode.Create);

        await file.CopyToAsync(stream);

        return $"/agreements/{uniqueFileName}";
    }
}