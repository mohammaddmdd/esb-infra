namespace ServiceBus.Dashboard.UI.Infra
{
    public class ElementSharedFiled
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Type { get; set; } = "text";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public bool Disabled { get; set; } = false;
        public bool IsRequired { get; set; } = false;
        public bool IsVisible { get; set; } = false;
        public string Placeholder { get; set; } = "";
        public bool HasEmptyItem { get; set; } = false;
        public bool IsLTR { get; set; } = false;
        public Action? ActionOnClick { get; set; }
        public string ActionText { get; set; } = "";
        public string ActionIcon { get; set; } = "";
    }
}
