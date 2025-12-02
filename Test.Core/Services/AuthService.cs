using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Test.Core.Configuration;
using Test.Core.Models;

namespace Test.Core.Services
{
    public class AuthService
    {
        private readonly JwtOptions _jwtOptions;

        // 💡 Inyección de la configuración a través de IOptions
        public AuthService(IOptions<JwtOptions> jwtOptions)
        {
            // Accede al objeto de opciones a través de .Value
            _jwtOptions = jwtOptions.Value;
        }

        public string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            // 💡 LEYENDO LA CLAVE SECRETA DESDE LA CONFIGURACIÓN INYECTADA
            var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);

           
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.userId.ToString()),
                new Claim(ClaimTypes.Name, user.email),
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
