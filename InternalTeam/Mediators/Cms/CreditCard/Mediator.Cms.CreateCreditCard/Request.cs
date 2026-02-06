using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.CreateCreditCard
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }

        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardAccountGroupCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardGroupCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double CreditLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        public List<string> GuarantorCustomerNumbers { get; set; }

        public List<string> GuaranteeSerialNumbers { get; set; }

        public List<double> UsedCosts { get; set; }

        public List<bool> IsForOthers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FeePayType { get; set; }

        public int? StampCount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int RequestType { get; set; }

        public double? GrantInterestRate { get; set; }

        public int? GrantInstallmentsCounts { get; set; }

        public bool? AutoDebitPayment { get; set; }

        public (bool isBadrequest, int rsCode) ValidateRequestModel(Request model)
        {
            if (model.RequestType != 0 && model.RequestType != 1)
                return (true, 2126);

            if (model.FeePayType < 2 || model.FeePayType > 4)
                return (true, 2127);

            if (model.GuaranteeSerialNumbers.IsListHasValue())
            {
                var GuaranteeSerialNumbersCount = model.GuaranteeSerialNumbers.Count;

                if ((GuaranteeSerialNumbersCount != model.UsedCosts?.Count && GuaranteeSerialNumbersCount != model.IsForOthers?.Count && model.UsedCosts?.Count < model.IsForOthers?.Count) || (model.UsedCosts?.Any(x => x <= 0) == true) || model.UsedCosts is null)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "UsedCosts" } });
                }
               
                if ((GuaranteeSerialNumbersCount != model.UsedCosts?.Count && GuaranteeSerialNumbersCount != model.IsForOthers?.Count && model.UsedCosts?.Count > model.IsForOthers?.Count) || model.UsedCosts?.Any(x => x <= 0) == true || model.IsForOthers is null)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "IsForOthers" } });

                }
                if (GuaranteeSerialNumbersCount != model.UsedCosts?.Count && model.UsedCosts?.Count == model.IsForOthers?.Count && GuaranteeSerialNumbersCount != model.IsForOthers?.Count)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "UsedCosts" }
                    ,new ErrorItem { Code = 1038, Desc = "", ParamName = "IsForOthers" }});
                }
                if (GuaranteeSerialNumbersCount != model.IsForOthers?.Count && GuaranteeSerialNumbersCount == model.UsedCosts?.Count)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "IsForOthers" } });

                }
                if (GuaranteeSerialNumbersCount == model.IsForOthers?.Count && GuaranteeSerialNumbersCount != model.UsedCosts?.Count)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "UsedCosts" } });

                }
            }
            else
            {
                if(model.IsForOthers is null && model.UsedCosts is not null)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "GuaranteeSerialNumbers" }
                    ,new ErrorItem { Code = 1038, Desc = "", ParamName = "IsForOthers" }});
                }
                if (model.IsForOthers is not null && model.UsedCosts is null)
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "GuaranteeSerialNumbers" }
                    ,new ErrorItem { Code = 1038, Desc = "", ParamName = "UsedCosts" }});
                }
                if (model.UsedCosts.IsListHasValue() && model.IsForOthers.IsListHasValue() && (model.UsedCosts?.Count < model.IsForOthers?.Count))
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "GuaranteeSerialNumbers" }
                    ,new ErrorItem { Code = 1038, Desc = "", ParamName = "UsedCosts" }});

                }
                if (model.UsedCosts.IsListHasValue() && model.IsForOthers.IsListHasValue() && (model.UsedCosts?.Count > model.IsForOthers?.Count))
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "GuaranteeSerialNumbers" }
                    ,new ErrorItem { Code = 1038, Desc = "", ParamName = "IsForOthers" }});

                }
                if (model.UsedCosts.IsListHasValue() && model.IsForOthers.IsListHasValue() && (model.UsedCosts?.Count == model.IsForOthers?.Count))
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "GuaranteeSerialNumbers" } });

                }
            }


            return (false, 1);
            //var maximumLimitation = dispatcherMessage.ApiOptions["CreateCreditCardMaximumLimitation"];
            //return
            //    (double.TryParse(maximumLimitation, out double maximumLimitationDouble) && model.CreditLimit > maximumLimitationDouble, 1038);

        }
    }

    public static class CustomCheck
    {
        public static bool IsListHasValue<T>(this List<T> list)
        {
            return list != null && list.Any();
        }
    }
}
