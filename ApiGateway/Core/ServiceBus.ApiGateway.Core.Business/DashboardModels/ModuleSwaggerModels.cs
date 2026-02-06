using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleSwaggerModels
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string ModuleSection { get; set; }
        public string AuthenticationSchema { get; set; }
        public List<ModuleApiSwaggerModels> ModuleApis { get; set; }
        public List<Header> Headers { get; set; }

    }

    public class ModuleApiSwaggerModels
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ApiName { get; set; }
        public string ApiUrl { get; set; }
        public string OperationId { get; set; }
        public bool IsActive { get; set; }
        public HttpMethodType MethodType { get; set; }
        public bool EnableCaching { get; set; }
        public int RunningStrategy { get; set; }
        public string Description { get; set; }
        public List<Header> Headers { get; set; }
        public List<ModuleApiInputOutpuTypesSwaggerModels> ModuleApiInputOutpuTypes { get; set; }

        public static ModuleApiSwaggerModels Set(ModuleApi moduleApi, string moduleName)
        {
            return new ModuleApiSwaggerModels
            {
                Id = moduleApi.Id,
                ApiName = moduleApi.ApiName,
                ApiUrl = moduleApi.ApiUrl,
                OperationId = moduleApi.OperationId,
                IsActive = moduleApi.IsActive,
                MethodType = moduleApi.MethodType,
                ModuleId = moduleApi.ModuleId,
                ModuleName = moduleName,
                EnableCaching = moduleApi.EnableCaching,
                RunningStrategy = moduleApi.RunningStrategy,
                Description = moduleApi.Description,
                ModuleApiInputOutpuTypes = moduleApi.ModuleApiInputOutputTypes.Select(a => new ModuleApiInputOutpuTypesSwaggerModels
                {
                    Cs = a.Cs,
                    Description = a.Description,
                    Dll = a.Dll,
                    Id = a.Id,
                    IsActive = a.IsActive,
                    IsOutput = a.IsOutput,
                    ModuleApiId = a.ModuleApiId,
                    BankName = a.Bank.Name
                }).ToList(),
                Headers = moduleApi.Headers.Concat(moduleApi.ModuleApiSteps.SelectMany(s => s.Headers)).ToList()
            };
        }

    }

    public class ModuleApiInputOutpuTypesSwaggerModels
    {
        public Guid Id { get; set; }
        public int ModuleApiId { get; set; }
        public string Cs { get; set; }
        public byte[] Dll { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsOutput { get; set; }
        public string BankName { get; set; }
    }


    public class HeaderSwaggerModels
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public int? ModuleId { get; set; }

        public static HeaderSwaggerModels Set(Header header)
        {
            return new HeaderSwaggerModels
            {
                Id = header.Id,
                ModuleId = header.ModuleId,
                OutgoingName = header.OutgoingName
            };
        }
    }
}
