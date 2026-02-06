using Mediator.In.Core.SearchChequeIssuance.Helpers;
using Mediator.In.Core.SearchChequeIssuance.Models.ResponseModel;

namespace Mediator.In.Core.SearchChequeIssuance.Models.ResultModel
{
    public class ResultChequeIssuance
    {
        public bool? RequestType { get; set; }

        public string ChequeNumber { get; set; }

        public string SayadSerialNumber { get; set; }

        public string Amount { get; set; }

        public bool? Status { get; set; }

        public string AcquireBankCode { get; set; }

        public string AcquireBranchCode { get; set; }

        public string DarVajh { get; set; }

        public string RequestDate { get; set; }

        public static ResultChequeIssuance Create(ResponseApiChequeIssuanceRequestVO data)
        {
            if (data == null)
                return null;

            return new ResultChequeIssuance()
            {
                RequestType = data.RequestType.ToNullableBool(),
                ChequeNumber = data.ChequeNumber,
                SayadSerialNumber = data.SayadSerialNumber,
                Amount = data.Amount,
                Status = data.RequestStatus.ToNullableBool(),
                AcquireBankCode = data.AcquireBankCode,
                AcquireBranchCode = data.AcquireBranchCode,
                DarVajh = data.DarVajh,
                RequestDate = data.RequestDate
            };
        }
    }
}
