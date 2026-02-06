using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models;
using ServiceBus.Dashboard.Api.SharedModel.CustomConverters;

namespace ServiceBus.Dashboard.Api.Feature.ModuleApis
{
    public class ModuleApisMapperProfile : Profile
    {
        public ModuleApisMapperProfile()
        {
            CreateMap<ModuleApiStep, ModuleApiStepDTO>()
            .ForPath(dest => dest.StepEndpointAddressId, opt => opt.MapFrom(src => src.RequestEndPoint.Id))
            .ForPath(dest => dest.StepEndpointAddressName, opt => opt.MapFrom(src => src.RequestEndPoint.Name))
            .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ParentStepId, opt => opt.MapFrom(src => src.ParentStepId))
            .ForMember(dest => dest.OperationKind, opt => opt.MapFrom(src => src.OperationKind))
            .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleApi.ModuleId))
            .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleApi.Module.Name))
            .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApi.Id))
            .ForMember(dest => dest.ModuleApiName, opt => opt.MapFrom(src => src.ModuleApi.ApiName))
            .ForMember(dest => dest.StepName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.StepNameSpace, opt => opt.MapFrom(src => src.NameSpace))
            .ForMember(dest => dest.StepReversible, opt => opt.MapFrom(src => src.Reversible))
            .ForMember(dest => dest.StepRequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
            .ForMember(dest => dest.StepAttachPath, opt => opt.MapFrom(src => src.AttachPath))
            .ForMember(dest => dest.StepSkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
            .ForPath(dest => dest.MediatorId, opt => opt.MapFrom(src => src.Mediator.Id))
            .ForMember(dest => dest.StepZone, opt => opt.MapFrom(src => src.Zone))
            .ForMember(dest => dest.PersistEndpointReq, opt => opt.MapFrom(src => src.PersistEndpointReq))
            .ForMember(dest => dest.EndpointAddressPath, opt => opt.MapFrom(src => src.RequestEndPoint.Address))
            .ForMember(dest => dest.UseSimulator, opt => opt.MapFrom(src => src.UseSimulator))
            .ForMember(dest => dest.Step, opt => opt.MapFrom(src => src.Step))
            .ForMember(dest => dest.IsIgnoreCookie, opt => opt.MapFrom(src => src.IsIgnoreCookie))
            .ForMember(dest => dest.CryptographyAlgorithm, opt => opt.MapFrom(src => src.CryptographyAlgorithm))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
            .ForMember(dest => dest.MediatorStepKind, opt => opt.MapFrom(src => src.MediatorStepKind))
            .ForMember(dest => dest.StepRunningKind, opt => opt.MapFrom(src => src.StepRunningKind))
            .ForMember(dest => dest.ClientAccessKind, opt => opt.MapFrom(src => src.ClientAccessKind))
            .ForMember(dest => dest.RecordStepData, opt => opt.ConvertUsing(new StringToIntListAutoMapperConverter(), src => src.RecordStepData))
            .ForMember(dest => dest.SendAckBeforeProcessUI, opt => opt.MapFrom(src => src.SendAckBeforeProcess))
            .ForMember(dest => dest.ClientAccessKind, opt => opt.MapFrom(src => src.ClientAccessKind))
            .ForMember(dest => dest.SendAckBeforeProcessUI, opt => opt.MapFrom(src => src.SendAckBeforeProcess))
            .ForMember(dest => dest.OperationId, opt => opt.MapFrom(src => src.ModuleApi.OperationId))
            .ForMember(dest => dest.RequestQueue, opt => opt.MapFrom(src => src.RequestQueue))
            .ForMember(dest => dest.ResponseQueue, opt => opt.MapFrom(src => src.ResponseQueue))
            .ForMember(dest => dest.IsServiceLevelTransaction, opt => opt.MapFrom(src => src.IsServiceLevelTransaction))
            .ForMember(dest => dest.ApiUrl, opt => opt.MapFrom(src => src.ModuleApi.ApiUrl))
            .ForMember(dest => dest.RequestBodyLogState, opt => opt.MapFrom(src => src.RequestBodyLogState))
            .ForMember(dest => dest.ResponseBodyLogState, opt => opt.MapFrom(src => src.ResponseBodyLogState));


            CreateMap<CreateModuleApiStepCommand, ModuleApiStepCreateModel>()
             .ForPath(dest => dest.EndpointAddressId, opt => opt.MapFrom(src => src.StepEndpointAddressId))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.StepName))
             .ForMember(dest => dest.ParentStepId, opt => opt.MapFrom(src => src.ParentStepId))
             .ForMember(dest => dest.OperationKind, opt => opt.MapFrom(src => src.OperationKind))
             .ForMember(dest => dest.Namespace, opt => opt.MapFrom(src => src.StepNameSpace))
             .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.StepSkipProviderErrors))
             .ForMember(dest => dest.MediatorStepKind, opt => opt.MapFrom(src => src.MediatorStepKind))
             .ForMember(dest => dest.StepRunningKind, opt => opt.MapFrom(src => src.StepRunningKind))
             .ForMember(dest => dest.RecordStepData, opt => opt.MapFrom(src => src.RecordStepData))
             .ForPath(dest => dest.MediatorId, opt => opt.MapFrom(src => src.MediatorId))
             .ForPath(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.StepRequestTimeout))
             .ForPath(dest => dest.AttachPath, opt => opt.MapFrom(src => src.StepAttachPath))
             .ForPath(dest => dest.UseSimulator, opt => opt.MapFrom(src => src.UseSimulator))
             .ForPath(dest => dest.PersistEndpointReq, opt => opt.MapFrom(src => src.PersistEndpointReq))
             .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.StepReversible))
             .ForMember(dest => dest.CryptographyAlgorithm, opt => opt.MapFrom(src => src.CryptographyAlgorithm))
             .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
             .ForMember(dest => dest.RequestQueue, opt => opt.MapFrom(src => src.RequestQueue))
             .ForMember(dest => dest.ResponseQueue, opt => opt.MapFrom(src => src.ResponseQueue))
             .ForMember(dest => dest.ClientAccessKind, opt => opt.MapFrom(src => src.ClientAccessKind))
             .ForMember(dest => dest.IsServiceLevelTransaction, opt => opt.MapFrom(src => src.IsServiceLevelTransaction))
             .ForMember(dest => dest.SendAckBeforeProcess, opt => opt.MapFrom(src => src.SendAckBeforeProcess))
             .ForMember(dest => dest.RequestBodyLogState, opt => opt.MapFrom(src => src.RequestBodyLogState))
             .ForMember(dest => dest.ResponseBodyLogState, opt => opt.MapFrom(src => src.ResponseBodyLogState));

            CreateMap<UpdateModuleApiStepCommand, ModuleApiStepUpdateModel>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
             .ForMember(dest => dest.ParentStepId, opt => opt.MapFrom(src => src.ParentStepId))
            .ForMember(dest => dest.OperationKind, opt => opt.MapFrom(src => src.OperationKind))
             .ForMember(dest => dest.Step, opt => opt.MapFrom(src => src.Step))
             .ForPath(dest => dest.EndpointAddressId, opt => opt.MapFrom(src => src.StepEndpointAddressId))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.StepName))
             .ForMember(dest => dest.Namespace, opt => opt.MapFrom(src => src.StepNameSpace))
             .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.StepZone))
             .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.StepSkipProviderErrors))
             .ForMember(dest => dest.MediatorStepKind, opt => opt.MapFrom(src => src.MediatorStepKind))
             .ForMember(dest => dest.StepRunningKind, opt => opt.MapFrom(src => src.StepRunningKind))
             .ForMember(dest => dest.RecordStepData, opt => opt.MapFrom(src => src.RecordStepData))
             .ForPath(dest => dest.MediatorId, opt => opt.MapFrom(src => src.MediatorId))
             .ForPath(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.StepRequestTimeout))
             .ForPath(dest => dest.AttachPath, opt => opt.MapFrom(src => src.StepAttachPath))
             .ForPath(dest => dest.UseSimulator, opt => opt.MapFrom(src => src.UseSimulator))
             .ForPath(dest => dest.PersistEndpointReq, opt => opt.MapFrom(src => src.PersistEndpointReq))
             .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.StepReversible))
             .ForMember(dest => dest.IsIgnoreCookie, opt => opt.MapFrom(src => src.IsIgnoreCookie))
             .ForMember(dest => dest.CryptographyAlgorithm, opt => opt.MapFrom(src => src.CryptographyAlgorithm))
             .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
             .ForMember(dest => dest.RequestQueue, opt => opt.MapFrom(src => src.RequestQueue))
             .ForMember(dest => dest.ResponseQueue, opt => opt.MapFrom(src => src.ResponseQueue))
             .ForMember(dest => dest.ClientAccessKind, opt => opt.MapFrom(src => src.ClientAccessKind))
             .ForMember(dest => dest.IsServiceLevelTransaction, opt => opt.MapFrom(src => src.IsServiceLevelTransaction))
             .ForMember(dest => dest.SendAckBeforeProcess, opt => opt.MapFrom(src => src.SendAckBeforeProcess))
             .ForMember(dest => dest.RequestBodyLogState, opt => opt.MapFrom(src => src.RequestBodyLogState))
             .ForMember(dest => dest.ResponseBodyLogState, opt => opt.MapFrom(src => src.ResponseBodyLogState));

            CreateMap<ModuleApiStepImportModel, ModuleApiStepUpdateModel>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.ParentStepId, opt => opt.MapFrom(src => src.ParentStepId))
             .ForMember(dest => dest.OperationKind, opt => opt.MapFrom(src => src.OperationKind))
             .ForMember(dest => dest.RecordStepData, opt => opt.MapFrom(src => src.RecordStepData))
             .ForMember(dest => dest.Step, opt => opt.MapFrom(src => src.Step))
             .ForMember(dest => dest.EndpointAddressId, opt => opt.MapFrom(src => src.EndpointAddressId))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
             .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.Zone))
             .ForMember(dest => dest.PersistEndpointReq, opt => opt.MapFrom(src => src.PersistEndpointReq))
             .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
             .ForMember(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
             .ForMember(dest => dest.AttachPath, opt => opt.MapFrom(src => src.AttachPath))
             .ForMember(dest => dest.UseSimulator, opt => opt.MapFrom(src => src.UseSimulatior))
             .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.Reversible))
             .ForMember(dest => dest.IsIgnoreCookie, opt => opt.MapFrom(src => src.IsIgnoreCookie))
             .ForMember(dest => dest.CryptographyAlgorithm, opt => opt.MapFrom(src => src.CryptographyAlgorithm))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
             .ForMember(dest => dest.RequestQueue, opt => opt.MapFrom(src => src.RequestQueue))
             .ForMember(dest => dest.ResponseQueue, opt => opt.MapFrom(src => src.ResponseQueue))
             .ForMember(dest => dest.RequestBodyLogState, opt => opt.MapFrom(src => src.RequestBodyLogState))
             .ForMember(dest => dest.ResponseBodyLogState, opt => opt.MapFrom(src => src.ResponseBodyLogState))
             .ForMember(dest => dest.IsServiceLevelTransaction, opt => opt.MapFrom(src => src.IsServiceLevelTransaction))
             .ForMember(dest => dest.SendAckBeforeProcess, opt => opt.MapFrom(src => src.SendAckBeforeProcess));

            CreateMap<SoapModuleApiReplaceItem, SoapModuleApiReplaceItemDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ItemRoute, opt => opt.MapFrom(src => src.ItemRoute))
                .ForMember(dest => dest.ReplaceName, opt => opt.MapFrom(src => src.ReplaceName));

            CreateMap<SoapModuleApiReplaceItemUpdateModel, SoapModuleApiReplaceItem>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ItemRoute, opt => opt.MapFrom(src => src.ItemRoute))
                .ForMember(dest => dest.ReplaceName, opt => opt.MapFrom(src => src.ReplaceName));

            CreateMap<UpdateSoapModuleApiReplaceItemCommand, SoapModuleApiReplaceItemUpdateModel>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.ItemRoute, opt => opt.MapFrom(src => src.ItemRoute))
               .ForMember(dest => dest.ReplaceName, opt => opt.MapFrom(src => src.ReplaceName))
               .ForMember(dest => dest.EntityStatus, opt => opt.MapFrom(src => src.EntityStatus));

            CreateMap<ModuleApiRegex, ApiRegexDTO>()
             .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRoll.Id))
             .ForMember(dest => dest.ModuleApiLogPort, opt => opt.MapFrom(src => src.LogPort))
             .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
             .ForMember(dest => dest.RegexRollDescription, opt => opt.MapFrom(src => src.RegexRoll.Description))
             .ForMember(dest => dest.RegexRollName, opt => opt.MapFrom(src => src.RegexRoll.Name))
             .ForMember(dest => dest.RegexRollPattern, opt => opt.MapFrom(src => src.RegexRoll.Pattern))
             .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<ApiRegexDTO, ModuleApiRegex>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
              .ForPath(dest => dest.RegexRoll.Id, opt => opt.MapFrom(src => src.RegexRollId))
              .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.ModuleApiLogPort))
              .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
              .ForPath(dest => dest.RegexRoll.Description, opt => opt.MapFrom(src => src.RegexRollDescription))
              .ForPath(dest => dest.RegexRoll.Name, opt => opt.MapFrom(src => src.RegexRollName))
              .ForPath(dest => dest.RegexRoll.Pattern, opt => opt.MapFrom(src => src.RegexRollPattern))
              .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));


            CreateMap<ModuleApiRegex, ApiRegexUpdateModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ModuleApiLogPort, opt => opt.MapFrom(src => src.LogPort))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<ApiRegexUpdateModel, UpdateApiRegexCommand>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ModuleApiLogPort, opt => opt.MapFrom(src => src.ModuleApiLogPort))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRollId))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<UpdateApiRegexCommand, ApiRegexUpdateModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
            .ForMember(dest => dest.ModuleApiLogPort, opt => opt.MapFrom(src => src.ModuleApiLogPort))
            .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
            .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRollId))
            .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<CreateApiRegexCommand, ApiRegexCreateModel>()
                .ForMember(dest => dest.ModuleApiLogPort, opt => opt.MapFrom(src => src.ModuleApiLogPort))
                .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRollId))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<RegexRoll, RegexRollDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Pattern, opt => opt.MapFrom(src => src.Pattern));


            CreateMap<ModuleApiInputOutputType, ApiInputOutputTypeDTO>()
             .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.BankId, opt => opt.MapFrom(src => src.Bank.Id))
             .ForMember(dest => dest.BankName, opt => opt.MapFrom(src => src.Bank.Name))
             .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApi.Id))
             .ForMember(dest => dest.Cs, opt => opt.MapFrom(src => src.Cs))
             .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
             .ForMember(dest => dest.Dll, opt => opt.MapFrom(src => src.Dll))
             .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
             .ForMember(dest => dest.IsOutput, opt => opt.MapFrom(src => src.IsOutput));

            CreateMap<ApiInputOutputTypeDTO, ModuleApiInputOutputType>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
              .ForPath(dest => dest.Bank.Id, opt => opt.MapFrom(src => src.BankId))
              .ForPath(dest => dest.Bank.Name, opt => opt.MapFrom(src => src.BankName))
              .ForPath(dest => dest.ModuleApi.Id, opt => opt.MapFrom(src => src.ModuleApiId))
              .ForMember(dest => dest.Cs, opt => opt.MapFrom(src => src.Cs))
              .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
              .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
              .ForMember(dest => dest.Dll, opt => opt.MapFrom(src => src.Dll));

            CreateMap<CreateApiInputOutputTypeCommand, ApiInputOutputTypeCreateModel>()
                .ForMember(dest => dest.BankId, opt => opt.MapFrom(src => src.BankId))
                .ForMember(dest => dest.Cs, opt => opt.MapFrom(src => src.Cs))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.IsOutput, opt => opt.MapFrom(src => src.IsOutput));

            CreateMap<ModuleApiInputOutputType, ApiInputOutputTypeUpdateModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Cs, opt => opt.MapFrom(src => src.Cs))
                .ForMember(dest => dest.BankId, opt => opt.MapFrom(src => src.Bank.Id))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.IsOutput, opt => opt.MapFrom(src => src.IsOutput));

            CreateMap<ApiInputOutputTypeUpdateModel, UpdateApiInputTypeCommand>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Cs, opt => opt.MapFrom(src => src.Cs))
                .ForMember(dest => dest.BankId, opt => opt.MapFrom(src => src.BankId))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.IsOutput, opt => opt.MapFrom(src => src.IsOutput));

            CreateMap<UpdateApiInputTypeCommand, ApiInputOutputTypeUpdateModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
            .ForMember(dest => dest.BankId, opt => opt.MapFrom(src => src.BankId))
            .ForMember(dest => dest.Cs, opt => opt.MapFrom(src => src.Cs))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.IsOutput, opt => opt.MapFrom(src => src.IsOutput));

            CreateMap<CreateApiCacheItemCommand, ModuleApiCacheItemCreateModel>()
               .ForMember(dest => dest.InputSelectorString, opt => opt.MapFrom(src => src.InputSelectorString));

            CreateMap<ModuleApiCacheItemCreateModel, CreateApiCacheItemCommand>()
            .ForMember(dest => dest.InputSelectorString, opt => opt.MapFrom(src => src.InputSelectorString));


            CreateMap<UpdateApiCacheItemCommand, ModuleApiCacheItemUpdateModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
            .ForMember(dest => dest.InputSelectorString, opt => opt.MapFrom(src => src.InputSelectorString));

            CreateMap<ModuleApiCacheItemUpdateModel, UpdateApiCacheItemCommand>()
            .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.InputSelectorString, opt => opt.MapFrom(src => src.InputSelectorString));


            CreateMap<ApiCacheItemDTO, ModuleApiCacheItem>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
            .ForMember(dest => dest.InputSelectorString, opt => opt.MapFrom(src => src.InputSelectorString));

            CreateMap<ModuleApiCacheItem, ApiCacheItemDTO>()
            .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.InputSelectorString, opt => opt.MapFrom(src => src.InputSelectorString));

            CreateMap<ModuleApiStepClientDTO, ModuleApiStepClient>()
            .ForMember(dest => dest.ModuleApiStepId, opt => opt.MapFrom(src => src.ModuleApiStepId))
            .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId));

            CreateMap<ModuleApiStepClient, ModuleApiStepClientDTO>()
            .ForMember(dest => dest.ModuleApiStepId, opt => opt.MapFrom(src => src.ModuleApiStepId))
            .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId));


        }
    }
}