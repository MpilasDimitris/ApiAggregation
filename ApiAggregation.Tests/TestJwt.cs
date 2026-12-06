using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace ApiAggregation.Tests
{
    internal static class TestJwt
    {
        private const string Issuer = "ApiAggregation.Tests";
        private const string Audience = "ApiAggregation.Api";

        private static readonly SymmetricSecurityKey SigningKey =
            new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

        public static void Configure(IServiceCollection services)
        {
            services.PostConfigure<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme,
                options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = Issuer,
                        ValidateAudience = true,
                        ValidAudience = Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = SigningKey
                    };
                });
        }

        public static void Authorize(HttpClient client)
        {
            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: new SigningCredentials(
                    SigningKey, SecurityAlgorithms.HmacSha256));

            var tokenText = new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", tokenText);
        }
    }
}