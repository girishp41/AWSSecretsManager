using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using AWSSecretsManager.Models;
using System.Text.Json;

namespace AWSSecretsManager.Services
{
    public class SecretService
    {
        private readonly IAmazonSecretsManager _client;

        public SecretService()
        {
            _client = new AmazonSecretsManagerClient();
        }

        public async Task<DbSecret> GetDbSecretAsync()
        {
            var request = new GetSecretValueRequest
            {
                SecretId = "prod/db/connection"
            };

            var response = await _client.GetSecretValueAsync(request);

            return JsonSerializer.Deserialize<DbSecret>(response.SecretString);
        }
    }
}
