namespace AWSSecretsManager.Models
{
    public class DbSecret
    {
        public string username { get; set; }
        public string password { get; set; }
        public string host { get; set; }
        public int port { get; set; }
        public string database { get; set; }
    }
}
