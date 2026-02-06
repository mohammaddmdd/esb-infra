using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.Dashboard.Api.SharedModel.CustomConverters;
using ServiceBus.Exceptions;
using System;
using System.Net;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ModuleApiDecisionMappingDto : ModuleApiDecisionMappingCreateDto
    {
        public Guid Id { get; set; }

        public static ModuleApiDecisionMappingDto Set(ModuleApiStepDecision model)
        {
            if (model == null) return null;

            return new ModuleApiDecisionMappingDto
            {
                Id = model.Id,
                Index = model.Index,
                Parameter = model.Parameter,
                ParamType = model.ParamType,
                Condition = model.Condition,
                Value = model.Value,
                Kind = model.Kind,
                ContentType = model.ContentType,
                HttpStatusCode = model.HttpStatusCode,
                Response = model.Response,
                GotoIndex = model.GotoIndex,
                ModuleApiStepId = model.ModuleApiStep?.Id,
                ModuleApiStepName = model.ModuleApiStep?.Name,
                MergeContent = model.MergeContent,
                ParentStepId = model.ModuleApiStep?.ParentStepId,
                OperationKind = model.ModuleApiStep == null ? ApiStepOperationKind.Standard : model.ModuleApiStep.OperationKind,
                ModuleApiStepRecordStepData = NumericListConverter.ConvertStringToIntList(model.ModuleApiStep == null ? null : model.ModuleApiStep.RecordStepData),
                RequestBodyLogState = model.ModuleApiStep == null ? LogState.Info : model.ModuleApiStep.RequestBodyLogState,
                ResponseBodyLogState = model.ModuleApiStep == null ? LogState.Info : model.ModuleApiStep.ResponseBodyLogState
            };
        }
    }

    public class ModuleApiDecisionMappingCreateDto
    {
        public int Index { get; set; }
        public string Parameter { get; set; }
        public string ParamType { get; set; }
        public string Condition { get; set; }
        public string Value { get; set; } = "";
        public string Kind { get; set; }
        public int? GotoIndex { get; set; }
        public string ContentType { get; set; }
        public bool MergeContent { get; set; }
        public HttpStatusCode? HttpStatusCode { get; set; }
        public string Response { get; set; }
        public Guid? ModuleApiStepId { get; set; }
        public Guid? ParentStepId { get; set; }
        public ApiStepOperationKind OperationKind { get; set; } = ApiStepOperationKind.Standard;
        public string ModuleApiStepName { get; set; }
        public List<int> ModuleApiStepRecordStepData { get; set; }
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }
        public void Validate()
        {
            //if (model == null)
            //    throw new EntityNotFoundException("مقادیر به صورت صحیح وارد نشده است", typeof(ModuleApiStepPropMapping), "");

            if (string.IsNullOrWhiteSpace(Parameter))
                throw new EntityNotFoundException("متغیر وارد نشده است", typeof(ModuleApiStepDecision), Parameter);

            if (string.IsNullOrWhiteSpace(ParamType))
                throw new EntityNotFoundException("نوع متغیر وارد نشده است", typeof(ModuleApiStepDecision), ParamType);

            if (string.IsNullOrWhiteSpace(Condition))
                throw new EntityNotFoundException("عملگر وارد نشده است", typeof(ModuleApiStepDecision), Condition);

            if (string.IsNullOrWhiteSpace(Kind))
                throw new EntityNotFoundException("صحت مقایسه وارد نشده است", typeof(ModuleApiStepDecision), Kind);


            if (Kind.ToLower() == "goto")
            {
                if (!GotoIndex.HasValue)
                    throw new EntityNotFoundException("ایندکس ارسال به مدیاتور یافت نشد", typeof(ModuleApiStepDecision), Parameter);
                ContentType = "";
                HttpStatusCode = null;
                Response = "";
            }
            else if (Kind.ToLower() == "return")
            {
                if (ContentType.ToLower() != "application/xml" && ContentType.ToLower() != "application/json")
                    throw new EntityNotFoundException("نوع محتوا برای انتخاب این جایگاه معتبر نیست", typeof(ModuleApiStepDecision), Parameter);
                if (!HttpStatusCode.HasValue)
                    throw new EntityNotFoundException("کد وضعیت http ارسال نشده است", typeof(ModuleApiStepDecision), Parameter);

                if (string.IsNullOrWhiteSpace(Response))
                    throw new EntityNotFoundException("محتوا پاسخ ارسال نشده است", typeof(ModuleApiStepDecision), Parameter);

                if (ContentType.ToLower() == "application/json" && !MergeContent)
                    PropCalculator.ValidateEsbJson(Response);

                GotoIndex = null;
            }
            else
                throw new EntityNotFoundException("نوع صحت مقایسه معتبر نیست", typeof(ModuleApiStepDecision), Parameter);
        }
    }
}
