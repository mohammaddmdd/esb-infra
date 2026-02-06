namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SoapModuleApiReplaceItem : Entity
    {
        public int Id { get; set; }
        public int ModuleApiId { get; set; }
        public ModuleApi ModuleApi { get; set; }
        public string ItemRoute { get; set; }
        public string ReplaceName { get; set; }

    }
}
