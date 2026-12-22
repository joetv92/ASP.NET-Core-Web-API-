using System.Collections.Generic;
using System.Net;
using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using SIZE.SERVICE;

namespace ecommerce_youtube_api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment; 

        public UploadController(IWebHostEnvironment environment )
        {
            _environment = environment; 
        }

        [HttpPost("banner")]
        public async Task<IActionResult> UploadImage()
        {
            try
            {
                var formCollection = await Request.ReadFormAsync();
                var file = formCollection.Files.First();
                var imageName = formCollection["imageName"].FirstOrDefault();
                // Validation du fichier
                if (file == null || file.Length == 0)
                    return BadRequest("Aucun fichier fourni."); 

                // Vérification du type de fichier
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(fileExtension) || !allowedExtensions.Contains(fileExtension))
                    return BadRequest("Type de fichier non autorisé.");

                // Créer un nom de fichier unique
                var fileName = imageName + Path.GetExtension(file.FileName);
                var uploadsDir = Path.Combine(_environment.ContentRootPath, "images", "banners");
                if (!Directory.Exists(uploadsDir))
                {
                    Directory.CreateDirectory(uploadsDir);
                }
                var imagePath = Path.Combine(uploadsDir, fileName);
                

                // Sauvegarder le fichier
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                 

                return Ok(fileName);
            }
            catch (Exception ex)
            { 
                return StatusCode((int)HttpStatusCode.InternalServerError, "Une erreur est survenue lors de l'upload.");
            }
        }
        [HttpPost("product")]
        public async Task<IActionResult> UploadImageProduct()
        {
            try
            {
                var formCollection = await Request.ReadFormAsync();
                var file = formCollection.Files.First();
                var imageName = formCollection["imageName"].FirstOrDefault();
                var productId = formCollection["productId"].FirstOrDefault();
                // Validation du fichier
                if (file == null || file.Length == 0)
                    return BadRequest("Aucun fichier fourni.");

                // Vérification du type de fichier
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(fileExtension) || !allowedExtensions.Contains(fileExtension))
                    return BadRequest("Type de fichier non autorisé.");

                // Créer un nom de fichier unique
                var fileName = imageName + Path.GetExtension(file.FileName);
                var uploadsDir = Path.Combine(_environment.ContentRootPath, "images", "products" , productId);
                if (!Directory.Exists(uploadsDir))
                {
                    Directory.CreateDirectory(uploadsDir);
                }
                var imagePath = Path.Combine(uploadsDir, fileName);


                // Sauvegarder le fichier
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }


                return Ok(fileName);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, "Une erreur est survenue lors de l'upload.");
            }
        }
    }
}
