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
    public class leilaoImagemController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public leilaoImagemController(Pro5010Context context)
        {
            _context = context;
        }

        #region Upload
        /// <summary>
        /// Upload imagem para servidor
        /// </summary>
        /// <param name="file"> Imagem </param>
        /// <param name="leilaoId"> ID do leilão </param>
        /// <returns>
        ///     Retorna BadRequest se não receber nenhuma imagem
        ///     Retorna Ok com o caminho da imagem
        /// </returns>
        [HttpPost("upload-leilao-images/{leilaoId}")]
        public async Task<IActionResult> UploadLeilaoImage(IFormFile file, int leilaoId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "imgs_leilao");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            var fileName = $"{leilaoId}{fileExtension}";

            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine("imgs_leilao", fileName).Replace("\\", "/");

            var image = new LeilaoImagem
            {
                Path = relativePath,
                LeilaoId = leilaoId
            };

            _context.LeilaoImagem.Add(image);
            await _context.SaveChangesAsync();

            return Ok(new { path = relativePath });
        }
        #endregion

        #region CURD
        /// <summary>
        /// Receber imagem
        /// </summary>
        /// <param name="id"> ID do leilão </param>
        /// <returns>
        ///     Retorna NotFound se não encontrar nenhuma imagem com ID de leilão igual ao ID recebido
        ///     Retorna o URL da imagem
        /// </returns>
        [HttpGet("leilao_img={id}")]
        public async Task<ActionResult<string>> GetLeilaoImagem(int id)
        {
            var imagePath = await _context.LeilaoImagem
                .Where(l => l.LeilaoId == id)
                .Select(i => i.Path)
                .FirstOrDefaultAsync();

            if (imagePath == null)
            {
                return NotFound();
            }

            var fileName = Path.GetFileName(imagePath); // just get the file name
            var imageUrl = $"http://localhost:5218/images/leilao/{fileName}";

            return Ok(imageUrl);
        }
        #endregion
    }
}
