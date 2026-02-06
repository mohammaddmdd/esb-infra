
namespace UpdateAppSettings.Models
{
    public class AppSetting
    {
        public Guid Id { get; set; }
        public string Key { get; set; }
        public string? Value { get; set; }
        public bool IsEncrypted { get; set; } = false;
    }
}
