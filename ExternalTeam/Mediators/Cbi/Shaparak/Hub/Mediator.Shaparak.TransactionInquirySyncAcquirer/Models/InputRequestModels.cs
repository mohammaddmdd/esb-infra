using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.TransactionInquirySyncAcquirer.Models
{
    public class InputRequest
    {
        private DateTime _gregorianTransactionDate;
        private string _registerDate;

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string ShaparakTID { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RegistrationDate
        {
            get => _registerDate;
            set
            {
                _registerDate = value;
                _gregorianTransactionDate = PersianDateTimeHelper.TryParse(value, out var persianDateTime) ? persianDateTime.ToDateTime() : DateTime.MinValue;
            }
        }
        public DateTime GregorianTransactionDate => _gregorianTransactionDate;

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TransactionId { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (GregorianTransactionDate == DateTime.MinValue)
                errorList.Add(new ErrorItemWithValue() { Code = 3309, ParamName = nameof(RegistrationDate), ParamPath = nameof(RegistrationDate), Values = new List<object> { RegistrationDate } });

            if (errorList.Any())
                throw new MediatorException("InputRequestNotValid", 1038, errorList);
        }
    }
}
