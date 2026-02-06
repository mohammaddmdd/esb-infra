using Mediator.Harim.GenerateOtpWithCardAuthenticate.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Harim.GenerateOtpWithCardAuthenticate.Order.Models
{
    public class InputRequest
    {
        //Ipg Input

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string ExpireYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }        

        //Otp Input

        public string Amount { get; set; }                
        
        public string Action { get; set; }                
        
        public string PayeeCard { get; set; }
        
        public string AcceptorTerminalId { get; set; }
        
        public string OtpRequesterId { get; set; }                
        
        public int? PinType { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();            

            if (!double.TryParse(CardNumber, out _) || CardNumber.Length < 16 || CardNumber.Length > 19)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(CardNumber), ParamPath = nameof(CardNumber) });
            
            if (!string.IsNullOrWhiteSpace(OtpRequesterId) && OtpRequesterId.Length > 8)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidBase64Length, ParamName = nameof(OtpRequesterId), ParamPath = nameof(OtpRequesterId) });            

            if (!string.IsNullOrWhiteSpace(AcceptorTerminalId) && AcceptorTerminalId.Length > 11)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidBase64Length, ParamName = nameof(AcceptorTerminalId), ParamPath = nameof(AcceptorTerminalId) });
            
            if (Action == "31" && Amount.ToSafeInt() != 0)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidInputAmount, ParamName = nameof(Amount), ParamPath = nameof(Amount) });           

            if (Action == "46" && string.IsNullOrWhiteSpace(PayeeCard))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(PayeeCard), ParamPath = nameof(PayeeCard) });            

            if (PinType != null && (PinType != 1 && PinType != 2))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidPinType, ParamName = nameof(PinType), ParamPath = nameof(PinType) });                        
            
            if (errorList.Count != 0)
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList: errorList);                                      
        }
    }
}
