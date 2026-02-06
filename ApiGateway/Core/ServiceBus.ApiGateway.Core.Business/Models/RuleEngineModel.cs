using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class RuleEngineModel
    {
        public string Title { get; set; }
        public string GeneralError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public List<BusinessRuleTemplateMediatorModel> MediatorSteps { get; set; }
        public string JsonRequest { get; set; }
    }

    public class RuleEngineItemModel: IRuleEngineItem
    {
        public RuleEngineItemModel()
        {
            Values=new List<object>();
        }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public InputPlace InputPlace { get; set; }
        public string InputSelectorString { get; set; }
        public List<object> Values { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
    }

    public class RuleEngineBasicMediatorModel: IRuleEngineBasicMediator
    {
        public string SpecialError { get; set; }
        public string GeneralError { get; set; }
        public int? ErrorStatusCode { get; set; }

        public static RuleEngineBasicMediatorModel Set(RuleEngineInternalModel model)
        {
            if (model == null)
                return null;
            return new RuleEngineBasicMediatorModel
            {
                SpecialError = model.SpecialError,
                GeneralError = model.GeneralError,
                ErrorStatusCode = model.ErrorStatusCode
            };
        }

        public static RuleEngineBasicMediatorModel Set(RuleEngineServiceModel model)
        {
            if (model == null)
                return null;
            return new RuleEngineBasicMediatorModel
            {
                SpecialError = model.SpecialError,
                GeneralError = model.GeneralError,
                ErrorStatusCode = model.ErrorStatusCode
            };
        }

        public static RuleEngineBasicMediatorModel Set(RuleEngineOutPutFilterModel model)
        {
            if (model == null)
                return null;
            return new RuleEngineBasicMediatorModel
            {
                SpecialError = model.SpecialError,
                GeneralError = model.GeneralError,
                ErrorStatusCode = model.ErrorStatusCode
            };
        }
    }

    #region Internal

    public class RuleEngineInternalModel : RuleEngineModel
    {
        public RuleEngineInternalModel()
        {
            Items = new List<RuleEngineInternalItemModel>();
        }

        public List<RuleEngineInternalItemModel> Items { get; set; }

    }

    public class RuleEngineInternalItemModel : RuleEngineItemModel, IRuleEngineInternalItem
    {
        public RuleEngineInternalItemModel(BusinessRuleItemModel model)
        {
            ExpectedValues = model.ExpectedValues;
            OperatorName = model.OperatorName;
            OperatorTypeName = model.OperatorTypeName;
            OperatorInputType = model.OperatorInputType;
            Values = new List<object>();
            InputPlace = model.InputPlace;
            InputSelectorString = model.InputSelectorString;
            SpecificError = model.SpecificError;
            ErrorStatusCode = model.ErrorStatusCode;
            IsMandetory = model.IsMandetory;
            IsActive = model.IsActive;
        }

        public List<string> ExpectedValues { get; set; }
        public string OperatorName { get; set; }
        public string OperatorTypeName { get; set; }
        public BusinessRuleTemplateInputType? OperatorInputType { get; set; }
        
        public static RuleEngineInternalItemModel Create(BusinessRuleItemModel model)
        {
            return model == null ? null : new RuleEngineInternalItemModel(model);
        }
    }

    public class RuleEngineInternalBasicMediatorModel : IRuleEngineInternalBasicMediatorModel
    {
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public List<string> ExpectedValues { get; set; }
        public string OperatorName { get; set; }
        public string OperatorTypeName { get; set; }
        public BusinessRuleTemplateInputType? OperatorInputType { get; set; }
        public List<object> Values { get; set; }

        public static RuleEngineInternalBasicMediatorModel Set(IRuleEngineInternalItem model)
        {
            if (model == null)
                return null;
            return new RuleEngineInternalBasicMediatorModel
            {
                SpecificError = model.SpecificError,
                ErrorStatusCode = model.ErrorStatusCode,
                OperatorInputType = model.OperatorInputType,
                OperatorName = model.OperatorName,
                OperatorTypeName = model.OperatorTypeName,
                ExpectedValues = model.ExpectedValues,
                Values = model.Values
            };
        }
    }

    public class RuleEngineInternalMediatorModel: IRuleEngineInternalMediator
    {
        public RuleEngineBasicMediatorModel Common { get; set; }
        public List<RuleEngineInternalBasicMediatorModel> Items { get; set; }

        public static IRuleEngineInternalMediator Set(RuleEngineInternalModel model)
        {
            if (model == null)
                return null;

            return new RuleEngineInternalMediatorModel
            {
                Common = RuleEngineBasicMediatorModel.Set(model),
                Items = model.Items?.Select(RuleEngineInternalBasicMediatorModel.Set).ToList()
            };
        }
    }

    #endregion

    #region Service

    public class RuleEngineServiceModel : RuleEngineModel
    {
        public RuleEngineServiceModel()
        {
            Items = new List<RuleEngineServiceItemModel>();
        }
        public List<RuleEngineServiceItemModel> Items { get; set; }
    }

    public class RuleEngineServiceItemModel : RuleEngineItemModel, IRuleEngineServiceItem
    {
        public RuleEngineServiceItemModel(BusinessRuleItemModel model)
        {
            InputPlace = model.InputPlace;
            InputSelectorString = model.InputSelectorString;
            PropName = model.PropName;
            PropTypeName = model.PropTypeName;
            SpecificError = model.SpecificError;
            ErrorStatusCode = model.ErrorStatusCode;
            IsActive = model.IsActive;
            IsMandetory = model.IsMandetory;
        }
        public string PropName { get; set; }
        public string PropTypeName { get; set; }

        public static RuleEngineServiceItemModel Create(BusinessRuleItemModel model)
        {
            return model == null ? null : new RuleEngineServiceItemModel(model);
        }
    }

    public class RuleEngineServiceMediatorModel: IRuleEngineServiceMediator
    {
        public RuleEngineBasicMediatorModel Common { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string PropName { get; set; }
        public string PropTypeName { get; set; }
        public List<object> Values { get; set; }

        public static IRuleEngineServiceMediator Set(RuleEngineBasicMediatorModel commonModel, RuleEngineServiceItemModel itemModel)
        {
            return new RuleEngineServiceMediatorModel
            {
                Common = commonModel,
                SpecificError = itemModel?.SpecificError,
                ErrorStatusCode = itemModel?.ErrorStatusCode,
                PropName = itemModel?.PropName,
                PropTypeName = itemModel?.PropTypeName,
                Values = itemModel?.Values
            };
        }
        public static List<IRuleEngineServiceMediator> Set(RuleEngineServiceModel model)
        {
            if (model == null)
                return null;

            var common = RuleEngineBasicMediatorModel.Set(model);
            return model.Items?.Select(s=>Set(common,s)).ToList();
        }
    }
    #endregion

    #region Output

    public class RuleEngineOutputModel : RuleEngineModel
    {
        public RuleEngineBasicMediatorModel Common { get; set; }
        public List<string> Items { get; set; }
        public bool IsBlackList { get; set; }
    }

    public class RuleEngineOutputMediatorModel: IRuleEngineOutputMediator
    {
        public string OriginalResponseBody { get; set; }
        public string Title { get; set; }
        public string GeneralError { get; set; }
        public string SpecialError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public List<string> Items { get; set; }
        public bool IsBlackList { get; set; }

        public static IRuleEngineOutputMediator Set(string resBody,RuleEngineOutputModel model)
        {
            if (model == null)
                return null;
            return new RuleEngineOutputMediatorModel
            {
                OriginalResponseBody = resBody,
                ErrorStatusCode = model.ErrorStatusCode,
                Title = model.Title,
                SpecialError = model.SpecialError,
                GeneralError = model.GeneralError,
                Items = model.Items,
                IsBlackList = model.IsBlackList
            };
        }
    }

    #endregion

    #region OutPutFilter

    public class RuleEngineOutPutFilterModel : RuleEngineModel
    {
        public RuleEngineOutPutFilterModel()
        {
            Items = new List<RuleEngineOutPutFilterItemModel>();
        }

        public List<RuleEngineOutPutFilterItemModel> Items { get; set; }

    }

    public class RuleEngineOutPutFilterItemModel : RuleEngineItemModel, IRuleEngineOutPutFilterItem
    {
        public RuleEngineOutPutFilterItemModel(BusinessRuleItemModel model)
        {
            ExpectedValues = model.ExpectedValues;
            OperatorName = model.OperatorName;
            OperatorTypeName = model.OperatorTypeName;
            OperatorInputType = model.OperatorInputType;
            Values = new List<object>();
            InputPlace = model.InputPlace;
            InputSelectorString = model.InputSelectorString;
            SpecificError = model.SpecificError;
            ErrorStatusCode = model.ErrorStatusCode;
            DeletePath = model.DeletePath;
            IsMandetory = model.IsMandetory;
            IsActive = model.IsActive;
        }

        public List<string> ExpectedValues { get; set; }
        public string OperatorName { get; set; }
        public string OperatorTypeName { get; set; }
        public BusinessRuleTemplateInputType? OperatorInputType { get; set; }

        public static RuleEngineOutPutFilterItemModel Create(BusinessRuleItemModel model)
        {
            return model == null ? null : new RuleEngineOutPutFilterItemModel(model);
        }
    }

    public class RuleEngineOutPutFilterBasicMediatorModel : IRuleEngineOutPutFilterBasicMediatorModel
    {
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public List<string> ExpectedValues { get; set; }
        public string OperatorName { get; set; }
        public string OperatorTypeName { get; set; }
        public BusinessRuleTemplateInputType? OperatorInputType { get; set; }
        public List<object> Values { get; set; }
        public string InputSelectorString { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
        public static RuleEngineOutPutFilterBasicMediatorModel Set(IRuleEngineOutPutFilterItem model)
        {
            if (model == null)
                return null;
            return new RuleEngineOutPutFilterBasicMediatorModel
            {
                SpecificError = model.SpecificError,
                ErrorStatusCode = model.ErrorStatusCode,
                OperatorInputType = model.OperatorInputType,
                OperatorName = model.OperatorName,
                OperatorTypeName = model.OperatorTypeName,
                ExpectedValues = model.ExpectedValues,
                Values = model.Values,
                InputSelectorString = model.InputSelectorString,
                DeletePath = model.DeletePath,
                IsMandetory = model.IsMandetory,
                IsActive = model.IsActive,

            };
        }
    }

    public class RuleEngineOutPutFilterMediatorModel : IRuleEngineOutPutFilterMediator
    {
        public RuleEngineBasicMediatorModel Common { get; set; }
        public List<RuleEngineOutPutFilterBasicMediatorModel> Items { get; set; }

        public static IRuleEngineOutPutFilterMediator Set(RuleEngineOutPutFilterModel model)
        {
            if (model == null)
                return null;

            return new RuleEngineOutPutFilterMediatorModel
            {
                Common = RuleEngineBasicMediatorModel.Set(model),
                Items = model.Items?.Select(RuleEngineOutPutFilterBasicMediatorModel.Set).ToList()
            };
        }
    }

    #endregion

}
