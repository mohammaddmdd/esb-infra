using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result.Models
{
    public class Reponse
    {
        public SubModels.ResultData ResultData { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }    
}
