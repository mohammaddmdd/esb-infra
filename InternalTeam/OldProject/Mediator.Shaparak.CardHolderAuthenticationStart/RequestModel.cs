using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Shaparak.CardHolderAuthenticationStart
{

    public class GeneralRequestModel
    {
        public string TransactionId { get; set; }
        public string MobileNumber { get; set; }
        public string CardNumber { get; set; }

        public static GeneralRequestModel Set(ShaparakRequestModel shaparakRequestModel)
        {
            if (shaparakRequestModel == null)
                return null;
            return new GeneralRequestModel { TransactionId = shaparakRequestModel.trackingNumber, MobileNumber = shaparakRequestModel.cellphoneNumber, CardNumber = shaparakRequestModel.sourcePAN };
        }
    }

    public class ShaparakRequestModel
    {
        public string trackingNumber { get; set; }
        public string cellphoneNumber { get; set; }
        public string sourcePAN { get; set; }

        public (bool IsBadRequest, IReadOnlyList<ShaparakError> errorList) Validate()
        {
            var errorList = new List<ShaparakError>();

            if (string.IsNullOrWhiteSpace(trackingNumber))
                errorList.Add(ShaparakError.SetInvalidvalueModel("trackingNumber"));
            if (string.IsNullOrWhiteSpace(cellphoneNumber))
                errorList.Add(ShaparakError.SetInvalidvalueModel("cellphoneNumber"));
            if (string.IsNullOrWhiteSpace(cellphoneNumber))
                errorList.Add(ShaparakError.SetInvalidvalueModel("sourcePAN"));
            if (trackingNumber?.Length < 8 || trackingNumber?.Length > 64)
                errorList.Add(ShaparakError.SetInputDataWrongModel("trackingNumber"));
            if (cellphoneNumber?.Length != 11 || !cellphoneNumber.StartsWith("09"))
                errorList.Add(ShaparakError.SetInputDataWrongModel("cellphoneNumber"));
            if (sourcePAN?.Length < 16 || sourcePAN?.Length > 19)
                errorList.Add(ShaparakError.SetInputDataWrongModel("sourcePAN"));

            return (errorList.Any(), errorList);
        }
    }
}
