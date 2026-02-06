namespace Simulator.Shared.Models
{
    public class AppSettingsModel
    {
        public JwtAuthentication JwtAuthentication { get; set; }
    }
    public class JwtAuthentication
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string SecurityKey { get; set; }
    }
}
