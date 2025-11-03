using Azure.Core;
using ExamSystem.Features.Quiz.Model;

namespace ExamSystem.Shared
{
    public  static class UploadIconHelper
    {

        public static async Task<string> UploadIconAsync(IFormFile formFile)
        {
           

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName)}";

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "icons");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await formFile.CopyToAsync(stream);
            }

       
            var iconUrl = $"/icons/{fileName}";
            return iconUrl;
        }
    }
}
