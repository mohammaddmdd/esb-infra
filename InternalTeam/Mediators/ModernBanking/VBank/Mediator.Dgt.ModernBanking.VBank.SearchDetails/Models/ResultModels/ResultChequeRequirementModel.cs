using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultChequeRequirement
    {
        public long? UniqueNumber { get; set; }

        public decimal? Amount { get; set; }

        public string ChequeDate { get; set; }

        public string ReceiverName { get; set; }


        public static ResultChequeRequirement Create(ResponseChequeRequirement data)
        {
            if (data == null)
                return null;

            return new ResultChequeRequirement()
            {
                UniqueNumber = data.UniqueNumber,

                Amount = data.Amount,

                ChequeDate = data.ChequeDate,

                ReceiverName = data.ReceiverName,

            };
        }
    }
}
