using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.Auth
{
    public interface ITokenizer
    {
        public string Tokenize();
    }
    public class Tokenizer:ITokenizer
    {
        private readonly IConfiguration _configuration;
        public Tokenizer(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Tokenize()
        {
            bool isEnabled = Convert.ToBoolean(this._configuration.GetSection("JWT")["Enabled"]);
            if (isEnabled)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(this._configuration.GetSection("JWT")["Key"]);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] { new Claim("sub", "mrf") }),
                    Expires = DateTime.UtcNow.AddDays(30),
                    Issuer = this._configuration.GetSection("JWT")["Issuer"],
                    Audience = this._configuration.GetSection("JWT")["Audience"],
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            else
            {
                return this._configuration.GetSection("APIDetails")["AccessToken"];
            }
        }
    }
}
