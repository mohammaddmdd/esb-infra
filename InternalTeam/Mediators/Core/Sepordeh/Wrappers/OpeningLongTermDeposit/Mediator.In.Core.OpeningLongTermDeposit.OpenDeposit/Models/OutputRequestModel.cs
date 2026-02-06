using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Models
{
    internal class OutputRequestModel
    {
        public static OpenIncapableDepositRequestModel CreateOpenDepositwithInterestRequestModel(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, string requestTransactioId)
        {
            if (inputRequest == null)
                return null;

            List<string> customers = inputRequest.CustomerNumber.Split(',').ToList();
            List<DesDepositInfo> desDepositInfo = new List<DesDepositInfo>();

            if (inputRequest.DestinationEntity.AnyNotNull())
            {
                desDepositInfo = inputRequest.DestinationEntity.Select((x, i) => new DesDepositInfo()
                {
                    InterestDestDepositNumber = inputRequest.InterestDestDepositNumber.AnyNotNull() ? inputRequest.InterestDestDepositNumber[i] : null,
                    DestinationTypeCode = inputRequest.DestinationTypeCode.AnyNotNull() ? inputRequest.DestinationTypeCode[i] : null,
                    DestinationEntity = x,
                    InterestDepositPercent = inputRequest.InterestDepositPercent.AnyNotNull() ? inputRequest.InterestDepositPercent[i] : null,
                    CloseDestDepositNumber = inputRequest.CloseDestDepositNumber.AnyNotNull() ? inputRequest.CloseDestDepositNumber[i] : null,
                    CloseDepositPercent = inputRequest.CloseDepositPercent.AnyNotNull() ? inputRequest.CloseDepositPercent[i] : null
                }).ToList();
            }

            else if (inputRequest.InterestDestDepositNumber.AnyNotNull())
            {
                desDepositInfo = inputRequest.InterestDestDepositNumber?.Select((x, i) => new DesDepositInfo()
                {
                    InterestDestDepositNumber = x,
                    DestinationTypeCode = inputRequest.DestinationTypeCode.AnyNotNull() ? inputRequest.DestinationTypeCode[i] : null,
                    DestinationEntity = inputRequest.DestinationEntity.AnyNotNull() ? inputRequest.DestinationEntity[i] : null,
                    InterestDepositPercent = inputRequest.InterestDepositPercent.AnyNotNull() ? inputRequest.InterestDepositPercent[i] : null,
                    CloseDestDepositNumber = inputRequest.CloseDestDepositNumber.AnyNotNull() ? inputRequest.CloseDestDepositNumber[i] : null,
                    CloseDepositPercent = inputRequest.CloseDepositPercent.AnyNotNull() ? inputRequest.CloseDepositPercent[i] : null
                }).ToList();
            }

            else
            {
                desDepositInfo.Add(new DesDepositInfo()
                {
                    //DestinationTypeCode = "DIGITAL_DEPOSIT_DEST_TYPE",
                    //DestinationEntity = inputRequest.SourceDepNum,
                    //InterestDepositPercent = "100",
                    CloseDestDepositNumber = inputRequest.CloseDestDepositNumber.AnyNotNull() ? inputRequest.CloseDestDepositNumber.FirstOrDefault() : null,
                    CloseDepositPercent = inputRequest.CloseDepositPercent.AnyNotNull() ? inputRequest.CloseDepositPercent.FirstOrDefault() : null
                });
            }

            var payaInputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<NewPayaInputRequestModel>();
            
            return new OpenIncapableDepositRequestModel()
            {
                TransactionId = inputRequest.TransactionId,
                CustomerInfo = customers.Select((x, i) =>
                new CustomerInfo()
                {
                    CustomerNumber = x,
                    Portion = inputRequest.Portion[i],
                    RelationType = inputRequest.RelationType[i]
                }).ToList(),
                SignInfo = inputRequest.NewSignatures != null && inputRequest.NewSignatures.Any() ? inputRequest.NewSignatures.Select((x, i) => new SignDestInfo()
                {
                    NewSignatures = x,
                    SignType = inputRequest.SignType[i]

                }).ToList() : null,
                DepositType = inputRequest.DeposType,
                Currency = inputRequest.Currency,
                CurrencyIsoCode = inputRequest.CurrencyIsoCode,
                WithdrawTool = inputRequest.WithdrawTool,
                SourceDeposit = null,
                Amount = "0",
                OpenerBranch = inputRequest.CurrentBranchCode,
                InterestDepositDay = inputRequest.InterestDepositDay,
                DesDepositInfo = desDepositInfo,
                CauseTypeCode = payaInputRequestModel.DetailType
            };
        }

        public class OpenIncapableDepositRequestModel
        {
            [JsonProperty(Required = Required.Always)]
            public List<CustomerInfo> CustomerInfo { get; set; }

            public string TransactionId { get; set; }

            public List<SignDestInfo> SignInfo { get; set; }

            [JsonProperty(Required = Required.Always)]
            [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
            public string DepositType { get; set; }

            [JsonProperty(Required = Required.Always)]
            [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
            public string Currency { get; set; }

            [JsonProperty(Required = Required.Always)]
            [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
            public string CurrencyIsoCode { get; set; }

            [JsonProperty(Required = Required.Always)]
            [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
            public string WithdrawTool { get; set; }

            public string SourceDeposit { get; set; }

            public string Amount { get; set; }

            public string OpenerBranch { get; set; }

            public List<DesDepositInfo> DesDepositInfo { get; set; }

            public int? InterestDepositDay { get; set; }

            public string CauseTypeCode { get; set; }
        }
        public class CustomerInfo
        {
            [JsonProperty(Required = Required.Always)]
            public string CustomerNumber { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string Portion { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string RelationType { get; set; }
        }

        public class SignDestInfo
        {
            public string NewSignatures { get; set; }
            public string SignType { get; set; }
        }

        public class DesDepositInfo
        {
            public string InterestDestDepositNumber { get; set; }
            public string DestinationTypeCode { get; set; }
            public string DestinationEntity { get; set; }
            public string InterestDepositPercent { get; set; }
            public string CloseDestDepositNumber { get; set; }
            public string CloseDepositPercent { get; set; }
        }
    }
}
