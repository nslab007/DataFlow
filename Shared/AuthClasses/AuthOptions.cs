namespace AuthClasses
{
    public class AuthOptions
    {
        public const string Authentication = "Authentication";
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string SecretKey { get; set; }
    }
}
