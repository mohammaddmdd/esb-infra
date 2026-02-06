using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResultModels
{
    public class ResultLosses
    {
        public string AnnoncementDate { get; set; }

        public string PaymentDate { get; set; }

        public string LossesCompanyDocNo { get; set; }

        public string LossesType { get; set; }

        public string PayAmount { get; set; }
        public static List<ResultLosses> Set(List<Losses> data)
        {
            if (data == null)
                return null;

            var results = data.Select(e => new ResultLosses
            {
                AnnoncementDate = e.Los?.HAncDte,
                PaymentDate = e.Los?.HPayDte,
                LossesCompanyDocNo = e.Los?.LosCmpDocNo,
                LossesType = e.Los?.LosTyp,
                PayAmount = e.Los?.PayAmnt,
            }).ToList();
            return results; 
        }
    }
}
