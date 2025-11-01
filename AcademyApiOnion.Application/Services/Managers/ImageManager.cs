using AcademyApiOnion.Application.Constants;
using AcademyApiOnion.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Application.Services.Managers
{
    public class ImageManager : IImageService
    {
        public async Task<string> SaveImageAsync(IFormFile file, string basePath)
        {
            if (file != null)
            {
                if (file.ContentType.StartsWith("image"))
                    throw new Exception("Only image file formats");

                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                var originalFileName = file.FileName;
                var fileExtension = Path.GetExtension(originalFileName);
                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                var uniqueFileName = $"{fileNameWithoutExtension}_{Guid.NewGuid()}{fileExtension}";

                var path = Path.Combine(FilePathConstants.StudentImagePath, uniqueFileName);

                var stream = new FileStream(path, FileMode.Create);
                await file.CopyToAsync(stream);
                stream.Close();

                return uniqueFileName;
            }

            return string.Empty;
        }
    }
}
