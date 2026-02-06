using Mediator.In.Core.InquiryUsableElectronicCheque.Models.ResponseModels;

namespace Mediator.In.Core.InquiryUsableElectronicCheque.Models.ResultModels
{
    public class ResultElectronicUsableChequeDetail
    {
        public string SayadNumber { get; set; }

        public string SerialNumber { get; set; }

        public string SeriesNumber { get; set; }

        public string DepositNumber { get; set; }

        public static ResultElectronicUsableChequeDetail Create(ResponseElectronicUsableChequeDetail data)
        {
            if (data == null)
                return null;

            return new ResultElectronicUsableChequeDetail()
            {
                SayadNumber = data.SayadNum,
                SerialNumber = data.SerialNumber,
                SeriesNumber = data.SeriesNumber,
                DepositNumber = data.DepositNumber,
            };
        }
    }
}
