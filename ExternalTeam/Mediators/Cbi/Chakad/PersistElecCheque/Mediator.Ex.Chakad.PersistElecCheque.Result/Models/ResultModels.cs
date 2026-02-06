using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.PersistElecCheque.Result.Models.SubModels;

namespace Mediator.Ex.Chakad.PersistElecCheque.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<ErrorItem> ErrorList { get; set; }       

        public static Result Set(ChequeIssueResponse response)
        {
            if (response == null)
                return null;

            return new Result
            {
                IsSuccess = response.RsCode ==1 ,
                Message = response.Message,
                RsCode = response.RsCode                
            };
        }        
    }
}
