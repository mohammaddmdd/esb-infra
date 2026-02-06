using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultInsurance> Result { get; set; }

        public static ResultData Create(Response response, List<ResponseInsurance> responseInsuranc)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = responseInsuranc?.Select(ResultInsurance.Create)?.ToList()
            };
        }
    }
}