using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.InquiryUsableElectronicChequeV2.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.ElectronicUsableChequeDetailsVOS == null)
                return null;

            return new ResultDataModel
            {
                Result = response.ElectronicUsableChequeDetailsVOS?.ElectronicUsableChequeDetailsVO?.Select(x =>
                new Result
                {
                    SayadNumber = x?.SayadNum,
                    SeriesNumber = x?.SeriesNumber,
                    SerialNumber = x?.SerialNumber,
                    DepositNumber = x?.DepositNumber
                }).ToList()
            };
        }
    }

    public class Result
    {
        public string SayadNumber { get; set; }
        public string SeriesNumber { get; set; }
        public string SerialNumber { get; set; }
        public string DepositNumber { get; set; }
    }
}
