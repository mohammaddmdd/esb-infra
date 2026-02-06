using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels
{
    public class InputRequest
    {
        [Description("اطلاعات لازم برای کشیدن چک")]
        [JsonProperty(Required = Required.Always)]  
        public InputCheque Cheque { get; set; }

        [Description("اطلاعات امضاء")]
        [JsonProperty(Required = Required.Always)]
        public InputSign Sign { get; set; }

        public string TransactionId { get; set; }

        public Dictionary<string, string> RequestHeaders { get; set; }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Cheque.AccountOwners == null || !Cheque.AccountOwners.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "AccountOwners", ParamPath = "Cheque.AccountOwners", Values = null });

            if (Cheque.Receivers == null || !Cheque.Receivers.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "Receivers", ParamPath = "Cheque.Receivers", Values = null });

            if (Cheque.Signers == null || !Cheque.Signers.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "Signers", ParamPath = "Cheque.Signers", Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
