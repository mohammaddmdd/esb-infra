using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Models
{
    public class InputRequestModel
    {
        public string SignValidationStartDate { get; set; }

        public string RelationValidationStartDate { get; set; }

        public string SignValidationEndDate { get; set; }

        public string RelationValidationEndDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DeposType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepNum { get; set; }

        public string DestDeposit { get; set; }

        public string DestinationIban { get; set; }

        public List<string> DestinationEntity { get; set; }

        public string DestinationTitle { get; set; }

        public string DestComment { get; set; }

        //public string DestinationTypeCode { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public string CurrentBranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFullName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> Portion { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> RelationType { get; set; }

        public List<string> NewSignatures { get; set; }

        public List<string> SignType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencyIsoCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string WithdrawTool { get; set; }

        public List<string> InterestDestDepositNumber { get; set; }

        public List<string> DestinationTypeCode { get; set; }

        public List<string> InterestDepositPercent { get; set; }

        public List<string> CloseDestDepositNumber { get; set; }

        public List<string> CloseDepositPercent { get; set; }

        public int? InterestDepositDay { get; set; }

        public string CauseTypeCode { get; set; }

        public void ValidateListCount()
        {
            var errorList = new List<ErrorItem>();

            var customerNumbers = CustomerNumber.Split(',');

            if (customerNumbers.Length != Portion.Count && customerNumbers.Length != RelationType.Count)
            {
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" });
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "Portion", ParamPath = "Portion" });
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "RelationType", ParamPath = "RelationType" });
            }

            if (NewSignatures?.Count != SignType?.Count)
            {
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "NewSignatures", ParamPath = "NewSignatures" });
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "SignType", ParamPath = "SignType" });
            }

            if (DestinationTypeCode != null || InterestDepositPercent != null || CloseDestDepositNumber != null || CloseDepositPercent != null)
            {
                if (DestinationEntity == null && InterestDestDepositNumber == null)
                {
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "DestinationEntity", ParamPath = "DestinationEntity" });
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "InterestDestDepositNumber", ParamPath = "InterestDestDepositNumber" });
                }
            }

            if (DestinationEntity != null && InterestDestDepositNumber != null)
            {
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "DestinationEntity", ParamPath = "DestinationEntity" });
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "InterestDestDepositNumber", ParamPath = "InterestDestDepositNumber" });
            }

            //DestinationEntity,DestinationTypeCode,InterestDepositPercent
            if (DestinationEntity != null)
            {
                if (DestinationEntity.Count != DestinationTypeCode?.Count ||
                    DestinationEntity.Count != InterestDepositPercent?.Count)
                {
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "DestinationEntity", ParamPath = "DestinationEntity" });
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "DestinationTypeCode", ParamPath = "DestinationTypeCode" });
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "InterestDepositPercent", ParamPath = "InterestDepositPercent" });
                }
            }
            else
            {
                //InterestDestDepositNumber,InterestDepositPercent
                if (InterestDestDepositNumber?.Count != InterestDepositPercent?.Count)
                {
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "InterestDestDepositNumber", ParamPath = "InterestDestDepositNumber" });
                    errorList.Add(new ErrorItem { Code = 2941, ParamName = "InterestDepositPercent", ParamPath = "InterestDepositPercent" });
                }
            }

            if (CloseDestDepositNumber?.Count != CloseDepositPercent?.Count)
            {
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "CloseDestDepositNumber", ParamPath = "CloseDestDepositNumber" });
                errorList.Add(new ErrorItem { Code = 2941, ParamName = "CloseDepositPercent", ParamPath = "CloseDepositPercent" });
            }

            if (errorList.Count > 0)
            {
                throw new MediatorException("Invalid input request.", 1038, errorList);
            }
        }
    }
}