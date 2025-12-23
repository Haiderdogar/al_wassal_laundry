using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;

namespace MyApp.Services
{
    public class GoogleAuthService
    {
        private readonly string _clientId;

        public GoogleAuthService(IConfiguration config)
        {
            _clientId = config["Google:ClientId"]
                ?? throw new InvalidOperationException("Google:ClientId is not configured in app settings.");
        }

        public async Task<GoogleJsonWebSignature.Payload> ValidateToken(string idToken)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new[] { _clientId }
            };

            return await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
        }
    }
}