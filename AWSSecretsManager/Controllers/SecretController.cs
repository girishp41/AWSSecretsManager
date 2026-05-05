using AWSSecretsManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AWSSecretsManager.Controllers
{
    [ApiController]
    [Route("api/secret")]
    public class SecretController : ControllerBase
    {
        private readonly SecretService _secretService;

        public SecretController(SecretService secretService)
        {
            _secretService = secretService;
        }

        [HttpGet("db")]
        public async Task<IActionResult> GetDbSecret()
        {
            var secret = await _secretService.GetDbSecretAsync();

            return Ok(new
            {
                secret.host,
                secret.port,
                secret.database
                // ⚠️ password expose mat karo
            });
        }
    }
}
