using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NumericString=>1194" })]
        public List<string> CustomerNumbers { get; set; }
        [JsonProperty(ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NumericString=>1194" })]
        public List<string> NationalCodes { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();
            if ((CustomerNumbers == null || !CustomerNumbers.Any()) && (NationalCodes == null || !NationalCodes.Any()))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(CustomerNumbers), ParamPath = nameof(CustomerNumbers), Values = new List<object> { CustomerNumbers } });

                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(NationalCodes), ParamPath = nameof(NationalCodes), Values = new List<object> { NationalCodes } });
            }
            if ((CustomerNumbers != null && CustomerNumbers.Any()) && (NationalCodes != null && NationalCodes.Any()))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.JustOneItemMustFill, ParamName = nameof(CustomerNumbers), ParamPath = nameof(CustomerNumbers), Values = new List<object> { CustomerNumbers } });

                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.JustOneItemMustFill, ParamName = nameof(NationalCodes), ParamPath = nameof(NationalCodes), Values = new List<object> { NationalCodes } });
            }
            if (errorList.Any())
                throw new MediatorException("invalid Input", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }

    public class SearchCustomerByNumberInputRequest
    {
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }
        public static SearchCustomerByNumberInputRequest Create(string customerNumber = "", string nationalCode = "")
        {
            if (string.IsNullOrWhiteSpace(customerNumber) && string.IsNullOrWhiteSpace(nationalCode)) return null;
            return new SearchCustomerByNumberInputRequest
            {
                CustomerNumber = customerNumber,
                NationalCode = nationalCode
            };
        }
    }
}
