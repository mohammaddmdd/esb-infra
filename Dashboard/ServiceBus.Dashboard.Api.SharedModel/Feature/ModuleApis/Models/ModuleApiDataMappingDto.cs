using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.Dashboard.Api.SharedModel.CustomConverters;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ModuleApiDataMappingDto
    {
        public Guid? Id { get; set; }
        public string MappingArea { get; set; }
        public string ContentType { get; set; }
        public Dictionary<string, string> _Headers { get; private set; } = new Dictionary<string, string>();
        public List<ModuleApiStepDataMappingKeyValue> Headers { get; set; }
        //{
        //    get
        //    {
        //        return _Headers?.Select(m => new ModuleApiStepDataMappingKeyValue { Key = m.Key, Value = m.Value }).ToList();
        //    }
        //    set { Headers = value; }
        //}

        public List<ModuleApiStepDataMappingKeyValue> EncodeParams { get; set; }
        //{
        //    get
        //    {
        //        try
        //        {
        //            return JsonConvert.DeserializeObject<List<KeyValuePair<string, string>>>(Content)?.Select(m => new ModuleApiStepDataMappingKeyValue { Key = m.Key, Value = m.Value }).ToList();
        //        }
        //        catch
        //        {
        //            return new List<ModuleApiStepDataMappingKeyValue>();
        //        }
        //    }
        //    set
        //    {
        //        try
        //        {
        //            Content = JsonConvert.SerializeObject(value?.Select(m => new KeyValuePair<string, string>(m.Key, m.Value)).ToList());
        //        }
        //        catch { }
        //    }
        //}

        public string Content { get; set; }
        public int? HttpStatusCode { get; set; }
        public bool MergeContent { get; set; }
        public Guid? ModuleApiStepId { get; set; }
        public Guid? ParentStepId { get; set; }
        public ApiStepOperationKind OperationKind { get; set; } = ApiStepOperationKind.Standard;
        public string ModuleApiStepName { get; set; }
        public string ModuleApiStepServiceAddress { get; set; }
        public string ModuleApiStepServiceRequestQueue { get; set; }
        public string ModuleApiStepServiceResponseQueue { get; set; }
        public List<int> ModuleApiStepRecordStepData { get; set; }
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }

        public static ModuleApiDataMappingDto Set(ModuleApiStepDataMapping model)
        {
            if (model == null) return null;

            ModuleApiDataMappingDto dto = new ModuleApiDataMappingDto
            {
                Id = model.Id,
                MappingArea = model.MappingArea,
                ContentType = model.ContentType,
                _Headers = model.Headers == null ? null : JsonConvert.DeserializeObject<Dictionary<string, string>>(model.Headers),

                Content = model.Content,
                HttpStatusCode = (int?)model.HttpStatusCode,
                MergeContent = model.MergeContent,
                ModuleApiStepId = model.ModuleApiStep?.Id,
                ModuleApiStepName = model.ModuleApiStep?.Name,
                ParentStepId = model.ModuleApiStep?.ParentStepId,
                OperationKind = model.ModuleApiStep == null ? ApiStepOperationKind.Standard : model.ModuleApiStep.OperationKind,
                ModuleApiStepServiceAddress = model.ModuleApiStep?.AttachPath,
                ModuleApiStepServiceRequestQueue = model.ModuleApiStep?.RequestQueue,
                ModuleApiStepServiceResponseQueue = model.ModuleApiStep?.ResponseQueue,
                ModuleApiStepRecordStepData = NumericListConverter.ConvertStringToIntList(model.ModuleApiStep == null ? null : model.ModuleApiStep.RecordStepData),
                RequestBodyLogState = model.ModuleApiStep == null ? LogState.Info : model.ModuleApiStep.RequestBodyLogState,
                ResponseBodyLogState = model.ModuleApiStep == null ? LogState.Info : model.ModuleApiStep.ResponseBodyLogState
            };

            if (dto._Headers != null)
                dto.Headers = dto._Headers?.Select(m => new ModuleApiStepDataMappingKeyValue { Key = m.Key, Value = m.Value }).ToList();

            if (dto.MappingArea == "UrlEncodedParam")
                try
                {
                    dto.EncodeParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(dto.Content)?
                        .Select(m => new ModuleApiStepDataMappingKeyValue
                        {
                            Key = m.Key,
                            Value = m.Value
                        }).ToList();
                }
                catch
                {
                    dto.EncodeParams = new List<ModuleApiStepDataMappingKeyValue>();
                }

            return dto;
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(MappingArea))
                throw new EntityNotFoundException("مقادیر به صورت صحیح وارد نشده است", typeof(ModuleApiStepDataMapping), ModuleApiStepName);

            if (MappingArea.ToLower() == "responsebody" && ContentType.ToLower() == "application/json" && !MergeContent)
                PropCalculator.ValidateEsbJson(Content);
        }
    }

    public class ModuleApiStepDataMappingKeyValue
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
