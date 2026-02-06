using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models
{
    public class ModuleDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ModuleTypeEunm ModuleType { get; set; }
        public string ModuleSection { get; set; }
        public bool IsEnabled { get; set; }
        public string AuthenticationSchema { get; set; }
        public string SoapTargetNamespace { get; set; }
        public ESBConnectionType ESBConnectionType { get; set; }
        public bool HasWsdl { get; set; }
		public bool BufferBigSizeReq { get; set; }
	}
}