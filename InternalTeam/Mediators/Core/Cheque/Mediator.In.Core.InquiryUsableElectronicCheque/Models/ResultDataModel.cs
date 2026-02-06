using Mediator.In.Core.InquiryUsableElectronicCheque.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.InquiryUsableElectronicCheque.Models
{
    public class ResultData
    {
        public List<ResultElectronicUsableChequeDetail> ElectronicUsableCheques { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ElectronicUsableCheques = response.ElectronicUsableCheque?.ElectronicUsableChequeDetails?.Select(ResultElectronicUsableChequeDetail.Create).ToList()
            };
        }
    }
}
