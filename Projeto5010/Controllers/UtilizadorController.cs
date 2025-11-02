using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Projeto5010.Models;
using Projeto5010.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Projeto5010.Controllers
{
    [Route("")]
    [ApiController]
    public class UtilizadorController : ControllerBase
    {
        private readonly Pro5010Context _context;
        private readonly IConfiguration _configuration;

        public UtilizadorController(Pro5010Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        #region Iniciar Sessão

        /// <summary>
        /// Realiza o login de um usuário verificando as credenciais (email e senha).
        /// </summary>
        /// <param name="login">Objeto contendo as credenciais de login (Email e Password)</param>
        /// <returns>
        ///     Retorna Ok com um token JWT, ID do usuário, nome e se é suporte ou não. 
        ///     Retorna Unauthorized caso as credenciais sejam inválidas.
        /// </returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login login)
        {
            //Safe Password Encryption
            var user = await _context.Utilizador
                .Where(u => u.Email.Trim() == login.Email)
                .Select(u => new { u.UtilizadorId, u.Nome, u.Password, u.IsSupport }) // Fetch only the hashed password
                .FirstOrDefaultAsync();

            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = GenerateJwtToken(user.UtilizadorId, user.Nome);

            return Ok(new
            {
                message = "Login successful",
                token,
                userID = user.UtilizadorId,
                userName = user.Nome,
                support = user.IsSupport
            });
        }
        #endregion

        #region Criar Conta

        /// <summary>
        /// Cria uma nova conta de usuário após validar o email, a senha e o código postal.
        /// </summary>
        /// <param name="newUser">Objeto com os dados do novo usuário a ser criado</param>
        /// <returns>
        ///     Retorna Ok com uma mensagem de sucesso e o token JWT gerado. 
        ///     Retorna Unauthorized se a conta já existir, BadRequest se o código postal for inválido ou a senha for vazia.
        /// </returns>
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] UtilizadorDTO newUser)
        {
            bool userExists = await _context.Utilizador
                .AnyAsync(u => u.Email == newUser.Email.ToLower().Trim());

            bool postalExists = await _context.CodigoPostal
                .AnyAsync(c => c.CodigoPostal1 == newUser.CodigoPostal);

            if (userExists)
                return Unauthorized(new { message = "Account already exists" });

            if (!postalExists)
                return BadRequest("Codigo Postal inválido");

            if (string.IsNullOrWhiteSpace(newUser.Password))
                return BadRequest("Password vazia");

            //create hashcoded password and insert user into db
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newUser.Password);
            newUser.Password = hashedPassword;

            // Map newUser DTO to Utilizador entity
            var user = new Utilizador
            {
                Nome = newUser.Nome.Trim(),
                Idade = newUser.Idade,
                Contato = newUser.Contato,
                Email = newUser.Email.ToLower().Trim(),
                Password = newUser.Password,
                Morada = newUser.Morada.Trim(),
                CodigoPostal = newUser.CodigoPostal.Trim(),
                IsSupport = false
            };

            _context.Utilizador.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user.UtilizadorId, user.Nome);

            return Ok(new 
            {
                message = "Account Created successfully",
                token
            });
        }
        #endregion

        #region Token JWT

        /// <summary>
        /// Gera um token JWT para um usuário, com base no seu ID e nome.
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="userName">Nome do usuário</param>
        /// <returns>
        ///     Retorna o token JWT gerado para autenticação.
        /// </returns>
        private string GenerateJwtToken(int userId, string userName)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userName),
                new Claim("userId", userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiresInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        #endregion

        #region Perfil Utilizador

        /// <summary>
        /// Retorna os detalhes do perfil de um usuário, incluindo nome, idade, contato, email, morada e código postal.
        /// </summary>
        /// <param name="userID">ID do usuário que deseja visualizar seu perfil</param>
        /// <returns>
        ///     Retorna Ok com os detalhes do usuário. 
        ///     Retorna NotFound se o usuário não for encontrado.
        /// </returns>
        [HttpGet("MyProfile")]
        public async Task<ActionResult<UtilizadorDTO>> GetProfile([FromQuery] int userID)
        {
            var user = await _context.Utilizador
                .Where(u => u.UtilizadorId == userID)
                .Select(u => new UtilizadorDTO
                {
                    Nome = u.Nome,
                    Idade = u.Idade,
                    Contato = u.Contato,
                    Email = u.Email,
                    Morada = u.Morada,
                    CodigoPostal = u.CodigoPostal,
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        /// <summary>
        /// Atualiza as informações do perfil de um usuário, como email, contato, morada e código postal. Também permite atualizar a senha.
        /// </summary>
        /// <param name="userID">ID do usuário a ser atualizado</param>
        /// <param name="newUser">Objeto com os novos dados do usuário</param>
        /// <returns>
        ///     Retorna Ok com a mensagem de sucesso. 
        ///     Retorna BadRequest se o email for inválido ou se o código postal for inválido.
        ///     Retorna Unauthorized se o email já estiver em uso por outro usuário.
        ///     Retorna NotFound se o usuário não for encontrado.
        /// </returns>
        [HttpPut("update={userID}")]
        public async Task<IActionResult> UpdateProfile(int userID, [FromBody] UtilizadorDTO newUser)
        {

            if (string.IsNullOrWhiteSpace(newUser.Email.Trim().ToLower()))
                return BadRequest("Email inválido");

            var user = await _context.Utilizador
                .FirstOrDefaultAsync(u => u.UtilizadorId == userID);

            if (user == null)
                return NotFound(new { message = "User not found" });

            bool postalExists = await _context.CodigoPostal
                .AnyAsync(c => c.CodigoPostal1 == newUser.CodigoPostal);

            if (!postalExists)
                return BadRequest("Codigo Postal inválido");

            bool emailUsed = await _context.Utilizador
                .AnyAsync(u => u.Email == newUser.Email.ToLower().Trim());
            
            if (emailUsed && (user.Email != newUser.Email.ToLower().Trim()))
                return Unauthorized("Email already being used by another account");

            user.Email = newUser.Email.Trim().ToLower();
            user.Contato = newUser.Contato;
            user.Morada = newUser.Morada.Trim();
            user.CodigoPostal = newUser.CodigoPostal.Trim();

            if (!string.IsNullOrWhiteSpace(newUser.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(newUser.Password);
            }
            
            _context.Utilizador.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Account updated successfully" });
        }

        #endregion
    }
}
