using System;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114;")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114;")]
        public string ShaparakTID { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss.fff)=>1194")]
        public string RegistrationDate
        {
            set
            {
                if (value != null && PersianDateTimeHelper.TryParse(value, out var persianDateTime))
                    RegisterDate = ((long)(persianDateTime.ToDateTime() - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds).ToString();
            }
        }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:12)=>1194;")]
        public long Amount { get; set; }

        public string RegisterDate { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Amount <= 0)
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(Amount), ParamPath = nameof(Amount), Values = new List<object> { Amount } });

            if (string.IsNullOrEmpty(RegisterDate))
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(RegistrationDate), ParamPath = nameof(RegistrationDate), Values = new List<object> { } });

            if (errorList.Any())
                throw new MediatorException("InputRequestNotValid", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
