using Newtonsoft.Json;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestCardAuthenticate
    {        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }
        
        public string Pin2 { get; set; }
        
        public string Cvv2 { get; set; }
        
        public string ExpireMonth { get; set; }
        
        public string ExpireYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }

        public string ClientEmail { get; set; }

        public string ClientIP { get; set; }

        public ulong LoadCard { get; set; }
        
        public string AppName { get; set; }

        public string ClientMobileNumber { get; set; }

        public string Track2 { get; set; }

        public string Pin1 { get; set; }
       
        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }
                                
        public async Task Validate(UtilityManagments utilityManagments)
        {
            var errorList = new List<ErrorItem>();

            if (!string.IsNullOrWhiteSpace(Track2))
            {
                if (string.IsNullOrWhiteSpace(Pin1))
                    errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(Pin1), ParamPath = nameof(Pin1), Values = new List<object> { Pin1 } });
            }
            else
            {
                if (string.IsNullOrWhiteSpace(Pin2) || string.IsNullOrWhiteSpace(Cvv2) || string.IsNullOrWhiteSpace(ExpireMonth) || string.IsNullOrWhiteSpace(ExpireYear))
                {
                    if (string.IsNullOrWhiteSpace(Pin2))
                        errorList.Add(new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(Pin2), ParamPath = nameof(Pin2) });
                    if (string.IsNullOrWhiteSpace(Cvv2))
                        errorList.Add(new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(Cvv2), ParamPath = nameof(Cvv2) });
                    if (string.IsNullOrWhiteSpace(ExpireMonth))
                        errorList.Add(new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(ExpireMonth), ParamPath = nameof(ExpireMonth) });
                    if (string.IsNullOrWhiteSpace(ExpireYear))
                        errorList.Add(new ErrorItem { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(ExpireYear), ParamPath = nameof(ExpireYear) });
                }
            }

            if (errorList.Count != 0)
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList: errorList);

            if (!await utilityManagments.CheckCardNumber(CardNumber,false))
                throw new MediatorException("InvalidCardNumber", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber), new[] { CardNumber });
           
            await utilityManagments.CheckCardValues(CardNumber, Pin2, Cvv2, ExpireMonth.ToSafeInt(), ExpireYear.ToSafeInt(), LoadCard, Terminal);
        }        
    }
}
