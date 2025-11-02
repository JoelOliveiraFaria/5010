using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Models;

namespace Projeto5010.Controllers
{
    [Route("")]
    [ApiController]
    public class AngariacaoImagemController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public AngariacaoImagemController(Pro5010Context context)
        {
            _context = context;
        }

        #region Upload
        /// <summary>
        /// Upload imagem para servidor
        /// </summary>
        /// <param name="file"> Imagem </param>
        /// <param name="angID"> ID da angariação </param>
        /// <returns>
        ///     Retorna BadRequest se não receber nenhuma imagem
        ///     Retorna Ok com o caminho da imagem
        /// </returns>
        [HttpPost("upload-angariacao-images/{angID}")]
        public async Task<IActionResult> UploadAngariacaoImage(IFormFile file, int angID)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "imgs_ang");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            var fileName = $"{angID}{fileExtension}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine("imgs_ang", fileName).Replace("\\", "/");

            var image = new AngariacaoImagem
            {
                Path = relativePath,
                AngariacaoId = angID
            };

            _context.AngariacaoImagem.Add(image);
            await _context.SaveChangesAsync();

            return Ok(new { path = relativePath });
        }
        #endregion

        #region CURD
        /// <summary>
        /// Receber imagem
        /// </summary>
        /// <param name="id"> ID da angariação </param>
        /// <returns>
        ///     Retorna NotFound se não encontrar nenhuma imagem com ID de angariação igual ao ID recebido
        ///     Retorna o URL da imagem
        /// </returns>
        [HttpGet("ang_img={id}")]
        public async Task<ActionResult<string>> GetAngariacaoImagem(int id)
        {
            var imagePath = await _context.AngariacaoImagem
                .Where(a => a.AngariacaoId == id)
                .Select(i => i.Path)
                .FirstOrDefaultAsync();

            if (imagePath == null)
            {
                return NotFound();
            }

            var fileName = Path.GetFileName(imagePath);
            var imageUrl = $"http://localhost:5218/images/ang/{fileName}";

            return Ok(imageUrl);
        }
        #endregion
    }
}
