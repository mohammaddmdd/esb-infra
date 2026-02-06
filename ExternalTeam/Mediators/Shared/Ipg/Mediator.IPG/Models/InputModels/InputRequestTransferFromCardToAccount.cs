using Newtonsoft.Json;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using Fanap.IPG.Common.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestTransferFromCardToAccount : BaseInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string ExpireYear { get; set; }

        public ulong LoadCard { get; set; }

        public UiLanguages Language { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DesDepositNumber { get; set; }
                
        public string TransferFromDesc { get; set; }

        public string TransferToDesc { get; set; }

        public string DesDepositName { get; set; }        

        public async Task Validate(UtilityManagments utilityManagments, string accountNumRegex)
        {
            if (!await utilityManagments.CheckCardNumber(CardNumber))
                throw new MediatorException("CardNumberInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber));

            if (!CommonUtility.CheckAccountNum(DesDepositNumber, accountNumRegex))
                throw new LocalException("WrongDestinationAccountNumberFormat", MessageText.INVALID_DEPOSITNUMBER, MessageResult.IncorrectAccountNumber, "DesAccountNumber", DesDepositNumber);

            await utilityManagments.CheckCardValues(CardNumber, Pin2, Cvv2, ExpireMonth.ToSafeInt(), ExpireYear.ToSafeInt(), LoadCard, Terminal);                        
        }
    }
}
