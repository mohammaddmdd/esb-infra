using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.Dashboard.Api.SharedModel.CustomConverters;
using ServiceBus.Exceptions;
using System;
using System.ComponentModel.DataAnnotations;
using static ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models.ModuleApiPropMappingDto;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ModuleApiPropMappingDto : ModuleApiPropMappingCreateDto
    {
        public Guid Id { get; set; }
        //public string ValuePlace { get; set; }
        //public string PropName { get; set; }
        //public string PropValuePaths { get; set; }
        //public string ContentType { get; set; }
        //public Guid? ModuleApiStepId { get; set; }

        public static ModuleApiPropMappingDto Set(ModuleApiStepPropMapping model)
        {
            if (model == null) return null;

            return new ModuleApiPropMappingDto
            {
                Id = model.Id,
                ContentType = model.ContentType,
                PropName = model.PropName,
                PropValuePaths = model.PropValuePaths,
                ValuePlace = model.ValuePlace,
                ModuleApiStepId = model.ModuleApiStep?.Id,
                ParentStepId = model.ModuleApiStep?.ParentStepId,
                OperationKind = model.ModuleApiStep == null ? ApiStepOperationKind.Standard : model.ModuleApiStep.OperationKind,
                ModuleApiStepRecordStepData = NumericListConverter.ConvertStringToIntList(model.ModuleApiStep == null ? null : model.ModuleApiStep.RecordStepData),
                RequestBodyLogState = model.ModuleApiStep == null ? LogState.Info : model.ModuleApiStep.RequestBodyLogState,
                ResponseBodyLogState = model.ModuleApiStep == null ? LogState.Info : model.ModuleApiStep.ResponseBodyLogState
            };
        }
    }

    public class ModuleApiPropMappingCreateDto
    {
        [Required(ErrorMessage = "مقدار دهی جایگاه اجباری است")]
        [MinLength(1)]
        public string ValuePlace { get; set; }
        [Required(ErrorMessage = "مقدار دهی متغیر اجباری است")]
        [MinLength(1)]
        public string PropName { get; set; }
        [Required(ErrorMessage = "مقدار دهی مسیر اجباری است")]
        [MinLength(1)]
        public string PropValuePaths { get; set; }
        public string ContentType { get; set; }
        public Guid? ModuleApiStepId { get; set; }
        public ApiStepOperationKind OperationKind { get; set; } = ApiStepOperationKind.Standard;
        public string ModuleApiStepName { get; set; }
        public Guid? ParentStepId { get; set; }
        public List<int> ModuleApiStepRecordStepData { get; set; }
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }

        public void Validate()
        {
            //if (model == null)
            //    throw new EntityNotFoundException("مقادیر به صورت صحیح وارد نشده است", typeof(ModuleApiStepPropMapping), "");

            if (string.IsNullOrWhiteSpace(PropName) ||
                string.IsNullOrWhiteSpace(PropValuePaths) ||
                string.IsNullOrWhiteSpace(ValuePlace))
                throw new EntityNotFoundException("مقادیر به صورت صحیح وارد نشده است", typeof(ModuleApiStepPropMapping), PropName);

            if (ValuePlace.ToLower() == "responsebody" || ValuePlace.ToLower() == "requestbody")
            {
                if (ContentType.ToLower() != "application/xml" && ContentType.ToLower() != "application/json")
                    throw new EntityNotFoundException("نوع محتوا برای انتخاب این جایگاه معتبر نیست", typeof(ModuleApiStepPropMapping), PropName);
            }
            else
            {
                ContentType = "";
            }
        }
    }

    public class ModuleApiPropMappingTestDto
    {
        public ModuleApiPropMappingDto ModuleApiPropMapping { get; set; }
        public string InputData { get; set; }
    }

    public enum PropMappingValuePlaceType
    {
        RequestBody,
        RequestQueryString,
        RequestHeader,
        ResponseBody,
        ResponseHeader,
        RedisService,
        Redis,
        AppSettings,
        StaticValues,
        InternalOperations
    }

}
