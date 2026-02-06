using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IBusinessRuleService
    {
        Task<List<BusinessRuleTemplate>> GetBusinessRuleTemplatesAsync(bool? isActive);
        Task<BusinessRuleTemplate> AddBusinessRuleTemplateAsync(BusinessRuleTemplateModel businessRuleTemplateCreateModel);
        Task<BusinessRuleTemplate> UpdateBusinessRuleTemplateAsync(BusinessRuleTemplateModel businessRuleTemplateCreateModel);
        Task DeleteBusinessRuleTemplateAsync(Guid businessRuleTemplateId);
        Task<bool> BulkUpdateBusinessRuleTemplateEnabledAsync(IEnumerable<Guid> ids, bool enabled, CancellationToken cancellationToken);
        Task<List<BusinessRuleTemplateProp>> GetBrtPropsAsync(Guid brtId);
        Task<BusinessRuleTemplateProp> AddBrtPropAsync(Guid brtId, BrtPropModel brtPropModel);
        Task<BusinessRuleTemplateProp> UpdateBrtPropAsync(Guid brtId, BrtPropModel brtPropModel);
        Task DeleteBrtPropAsync(Guid brtPropId);
        Task<List<BusinessRuleTemplateMediator>> GetBrtMediatorsAsync(Guid brtId);
        Task<BusinessRuleTemplateMediator> AddBrtMediatorAsync(Guid brtId, BrtMediatorModel brtMediatorModel);
        Task<BusinessRuleTemplateMediator> UpdateBrtMediatorAsync(Guid brtId, BrtMediatorModel brtMediatorModel);
        Task DeleteBrtMediatorAsync(Guid brtMediatorId);
        Task<List<BusinessRuleTemplatePropType>> GetBrtPropTypesAsync();
        Task<List<BusinessRule>> GetBusinessRuleAsync(int moduleApiId, int subscriptionApiId, Guid? businessRuleId);
        Task<Guid> InsertBusinessRuleAsync(BusinessRuleInsertModel insertModel, bool isFromFile = false);
        Task<List<BusinessRuleMap>> UpdateBusinessRuleAsync(BusinessRuleUpdateModel updateModel);
        Task<bool> BulkUpdateBusinessRuleEnabledFieldAsync(IEnumerable<Guid> businessRulesIds, bool enabled, CancellationToken cancellationToken);
        Task<bool> DeleteBusinessRuleAsync(Guid businessRuleId);
        Task<BusinessRule> GetBusinessRuleItemsServiceAsync(Guid businessRuleId);
        Task<BusinessRule> GetBusinessRuleItemsInternalAsync(Guid businessRuleId);
        Task<(List<BusinessRuleMap> RuleMaps, string BusinessRuleItemId)> InsertOrUpdateBusinessRuleItemAsync(BusinessRuleItemModel model);
        Task<List<BusinessRuleTemplatePropOperator>> GetBrtPropOperatorsAsync();
        Task<BusinessRuleTemplatePropOperator> AddBrtPropOperatorAsync(BrtPropOperatorModel brtPropOperatorModel);
        Task<BusinessRuleTemplatePropOperator> UpdateBrtPropOperatorAsync(BrtPropOperatorModel brtPropOperatorModel);
        Task DeleteBrtPropOperatorAsync(Guid brtPropOperatorId);
        Task<BusinessRule> GetBusinessRuleIncludeMapAndTemplateByIdAsync(Guid businessRuleId);
        Task<BusinessRuleTemplatePropType> AddBrtPropTypeAsync(BrtPropTypeModel brtPropTypeModel);
        Task<BusinessRuleTemplatePropType> UpdateBrtPropTypeAsync(BrtPropTypeModel brtPropTypeModel);
        Task DeleteBrtPropTypeAsync(Guid brtPropTypeId);
        Task<bool> DeleteBusinessRuleItemAsync(Guid businessRuleItemId);
        Task<BusinessRule> GetBusinessRuleByIdAsync(Guid businessRuleId);
        Task<List<BusinessRuleTemplatePropTypeMap>> GetBrtPropTypeMapsAsync(Guid brtId);
        Task<BusinessRuleTemplatePropTypeMap> AddBrtPropTypeMapAsync(Guid brtId, BrtPropTypeMapModel brtPropTypeMapModel);
        Task<BusinessRuleTemplatePropTypeMap> UpdateBrtPropTypeMapAsync(Guid brtId, BrtPropTypeMapModel brtPropTypeMapModel);
        Task DeleteBrtPropTypeMapAsync(Guid brtPropTypeMapId);
        Task<List<BusinessRuleMap>> GetBusinessRuleMapsAsync(int moduleApiId, int subscriptionApiId);
        Task<bool> InsertBusinessRuleMapAsync(BusinessRuleMapInsertModel insertModel);
        Task<bool> UpdateBusinessRuleMapAsync(BusinessRuleMapUpdateModel updateModel);
        Task<bool> DeleteBusinessRuleMapAsync(Guid businessRuleMapId);
        Task<BusinessRuleMap> GetBusinessRuleMapByIdAsync(Guid businessRuleMapId);
        Task<BusinessRuleOutputType> GetBusinessRuleOutputAsync(Guid brId);
        Task<bool> InsertOrUpdateBusinessRuleOutputAsync(BusinessRuleOutputModel outputModel);
        Task<bool> UpdateBusinessRuleOutputAsync(BusinessRuleOutputModel outputModel);
        Task<bool> DeleteBusinessRuleOutputAsync(Guid id);
        Task<string> ExportBrtListAsync(Guid businessRuleTemplateId);
        Task ImportBrtFromFile(string fileString);
        Task ImportRuleMapFromFile(string fileString, int moduleApiId, int subscriptionApiId);
        Task<bool> ExistImportBrtFromFile(string fileString);
        Task<List<BusinessRuleMap>> GetBusinessRuleMapsAsync(Guid businessRuleTemplateId);
  
        Task<string> ExportRuleMapListAsync(BusinessRuleMapExportModel model);
        Task<List<BusinessRuleTemplate>> GetWsBusinessRuleTemplatesAsync();
        Task<CheckClientBusinessRuleAccessModel> CheckClientBusinessRuleAccess(int clientId, string apiKey, string businessRuleId = "");
        //Task <int> GetSubsApiId(int clientId, string moduleName, string apiName);
        Task<int> GetSubsApiId(int clientId, string moduleName, string apiName);
        Task<int> GetSubsApiId(string apiKey, string moduleName, string apiName);
        Task<Guid> CheckBusinessRuleItemClient(Guid businessRuleItemId, string apiKey);
        Task<bool> CheckBusinessRuleClient(Guid businessRuleItemId, string apiKey);
        Task<List<BusinessRuleTemplatePropTypeMap>> GetAllBrtPropTypeMapsByBrtIdAsync(Guid brtId);
        Task<bool> IsExistBrtMediatorByBrtIdAsync(Guid brtId);
        Task<List<BusinessRuleTemplateMediator>> GetAllBrtMediatorsByBrtIdAsync(Guid brtId);
        Task<BusinessRuleTemplate> FindBusinessRuleTemplateAsync(Guid brtId);
        Task<bool> IsExistBrtPropTypeAsync(Guid brtPropTypeId);
        Task<bool> IsExistBrtMediatorAsync(Guid businessRuleTemplateId, Guid businessRuleTemplateMediatorId);
        Task<bool> IsExistImportBrtFromUploadedFile(string fileString);
        Task UpdateBusinessRuleTemplateAsync(string fileString);
        Task RemoveBusinessRuleAsync(Guid businessRuleId);
    }
}
