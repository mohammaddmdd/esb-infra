using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Wallet.Inquiry.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.Ex.Wallet.Inquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:30)=>1114")]
        public string WalletAccountNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int WalletType { get; set; }

        public long? FromAmount { get; set; }

        public long? ToAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1207;Length(10:10)=>1114")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1207;Length(10:10)=>1114")]
        public string ToDate { get; set; }

        public int? Number { get; set; }

        public string RequestNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PageIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PageSize { get; set; }

        public void Validate(List<string> validWalletTypes)
        {
            var errors = new List<ErrorItemWithValue>();

            if (!validWalletTypes.Any(x => x == WalletType.ToString()))
            {
                var error = new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(WalletType), ParamPath = nameof(WalletType), Values = new List<object> { WalletType } };
                errors.Add(error);
            }

            if (!string.IsNullOrWhiteSpace(FromDate) && !string.IsNullOrWhiteSpace(ToDate))
            {
                var gregorianFromDate = FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy-MM-dd");
                var gregorianToDate = ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy-MM-dd");
                var fromDate = DateTime.Parse(gregorianFromDate);
                var toDate = DateTime.Parse(gregorianToDate);
                if (fromDate > toDate)
                { 
                    errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.EndDateShouldBeGreaterThanStartDate, ParamName = nameof(FromDate), ParamPath = nameof(FromDate), Values = new List<object> { FromDate } });

                    errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.EndDateShouldBeGreaterThanStartDate, ParamName = nameof(ToDate), ParamPath = nameof(ToDate), Values = new List<object> { ToDate } });
                }
            }

            if (Number is null && string.IsNullOrWhiteSpace(FromDate) && string.IsNullOrWhiteSpace(ToDate))
            {
                errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(Number), ParamPath = nameof(Number), Values = new List<object> { Number } });
                errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(FromDate), ParamPath = nameof(FromDate), Values = new List<object> { FromDate } });
                errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(ToDate), ParamPath = nameof(ToDate), Values = new List<object> { ToDate } });
            }
            else if (Number is null)
            {
                if (string.IsNullOrWhiteSpace(FromDate))
                    errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.NoStartDateEntered, ParamName = nameof(FromDate), ParamPath = nameof(FromDate), Values = new List<object> { FromDate } });

                if (string.IsNullOrWhiteSpace(ToDate))
                    errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.NoEndDateEntered, ParamName = nameof(ToDate), ParamPath = nameof(ToDate), Values = new List<object> { ToDate } });
            }

            if (errors.Any())
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
