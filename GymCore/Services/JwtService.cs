using GymCore.Services.Dto;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace GymCore.Services
{
    public class JwtService : ITokenService
    {
        private readonly JwtOptionsDto _options;

        public JwtService(IOptions<JwtOptionsDto> options)
                {
                    _options = options.Value;
                }

        public string GenerateToken(UserDto user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secretkey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.Sha256);
            var token = new JwtSecurityToken(issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_options.AccessTokenLifetimeMinutes),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string RefreshToken()
        {
            byte[] rnd = new byte[64];
            using RandomNumberGenerator random = RandomNumberGenerator.Create();
            random.GetBytes(rnd);
            return Convert.ToBase64String(rnd);
        }
    }
}
