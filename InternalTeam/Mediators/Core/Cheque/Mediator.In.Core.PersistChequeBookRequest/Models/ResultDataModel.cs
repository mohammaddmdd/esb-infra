using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Core.PersistChequeBookRequest.Models
{
    public class ResultDataModel
    {
        public string ResultCode { get; set; }
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(PersistChequeBookServiceResultVO response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                ResultCode = response.ResultCode,
                TransactionCode = response.TransactionCode
            };
        }
    }
}


