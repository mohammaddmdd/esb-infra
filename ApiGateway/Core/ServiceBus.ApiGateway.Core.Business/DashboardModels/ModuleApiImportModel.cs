using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleApiImportModel
    {
        public ModuleApiImportModel()
        {
            SoapElementReplaces = new List<SoapItemReplaceModel>();
        }

        public string Name { get; set; }
        public string Path { get; set; }
        public string OperationId { get; set; }
        public string SoapAction { get; set; } = null;
        public HttpMethodType Method { get; set; }
        public List<SoapItemReplaceModel> SoapElementReplaces { get; set; }
    }
}