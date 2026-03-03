using apiAutenticacao.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
 using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

// Lógica para gerar o token JWT usando as configurações do appsettings.json
// Você pode usar bibliotecas como System.IdentityModel.Tokens.Jwt para criar o token
// e incluir as informações necessárias, como claims, expiração, etc.


namespace apiAutenticacao.Services
{
    public class TokenService
    {   //Injeção de dependencia para acessar as configurações do appsettings.json
        private readonly IConfiguration _configuration;
        //Construtor para receber a instância de Iconfiguration
        public TokenService(IConfiguration configuration) 
        {
            _configuration = configuration;
        }
        //Criamos um método chamado GenerateToken que irá gerar o token JWT. 
        public string GenerateToken(Usuario user)

        {   //Buscamos os valores do arquivo appsettings.json usando a interface IConfiguration
            string key = _configuration["Jwt:Key"]!;
            string issuer = _configuration["Jwt:Issuer"]!;
            string audience = _configuration["Jwt:Audience"]!;
            int durationInHours = int.Parse(_configuration["Jwt:ExpireAt"]!);

            //Converte a chave secreta para bytes

            var byteskey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(key));


            var credentials = new SigningCredentials(byteskey, SecurityAlgorithms.HmacSha256);

           

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Nome),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),



            };

            //Criamos o token JWT usando as informações coletadas

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddHours(durationInHours),
                signingCredentials: credentials
            );
            //Convertemos o token para uma string usando a classe JwtSecurityTokenHandler e retornamos o token gerado
            return new JwtSecurityTokenHandler().WriteToken(token); 
        }

    }

            
   
    
}

