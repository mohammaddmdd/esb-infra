using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestTransferCardToCard : InputRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)=>1107")]
        public decimal Amount { get; set; }

        public string Pin2 { get; set; }

        public string Cvv2 { get; set; }

        public int ExpireMonth { get; set; }

        public int ExpireYear { get; set; }

        public int ClientData { get; set; }

        public string AuthorizeRefNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DesCardName { get; set; }

        public string TransferFromDesc { get; set; }

        public string TransferToDesc { get; set; }

        public string SubAccFrom { get; set; }

        public ulong LoadCard { get; set; }

        public string Track2 { get; set; }

        public string Pin1 { get; set; }

        public async Task Validate(UtilityManagments utilityManagments)
        {
            if (DestinationCardNumber == SourceCardNumber)
            {
                var errorList = new List<ErrorItem>
                {
                    CommonHelpers.GetErrorItem((int)RsCodeType.SameSourceAndDestCardNumber, nameof(DestinationCardNumber), DestinationCardNumber),
                    CommonHelpers.GetErrorItem((int)RsCodeType.SameSourceAndDestCardNumber, nameof(SourceCardNumber), SourceCardNumber)
                };
                throw new MediatorException("SourceAndDestinationCardEquals", (int)RsCodeType.WrongInputParameters, errorList);
            }

            if (!await utilityManagments.CheckCardNumber(SourceCardNumber))
                throw new MediatorException("SourceCardInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(SourceCardNumber), SourceCardNumber));

            if (!await utilityManagments.CheckCardNumber(DestinationCardNumber))
                throw new MediatorException("DestinationCardInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(DestinationCardNumber), DestinationCardNumber));

            await utilityManagments.CheckCardValues(SourceCardNumber, Pin2, Cvv2, ExpireMonth, ExpireYear, LoadCard, Terminal);
        }
    }
}
