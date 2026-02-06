using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;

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

        public (bool IsBadRequest, IReadOnlyList<ShaparakError> errorList) Validate(DispatcherMessage dispatcherMessage)
        {
            var edqamBins = dispatcherMessage.ApiOptions["EdqamBins"].SplitString(",");

            var errorList = new List<ShaparakError>();

            if (string.IsNullOrWhiteSpace(trackingNumber))
                errorList.Add(ShaparakError.Set(ShaparkErrorCode.NotSendRequiredField, "trackingNumber", "Do not send the value for the required field"));
            else
            {
                if (trackingNumber?.Length < 8 || trackingNumber?.Length > 64)
                    errorList.Add(ShaparakError.Set(ShaparkErrorCode.DataOutsideRange, "trackingNumber", "Data outside the acceptable range", trackingNumber));
            }

            if (string.IsNullOrWhiteSpace(cellphoneNumber))
                errorList.Add(ShaparakError.Set(ShaparkErrorCode.NotSendRequiredField, "cellphoneNumber", "Do not send the value for the required field"));
            else
            {
                if (cellphoneNumber?.Length != 11)
                    errorList.Add(ShaparakError.Set(ShaparkErrorCode.DataOutsideRange, "cellphoneNumber", "Data outside the acceptable range", cellphoneNumber));
                if (cellphoneNumber.ToSafeLong() == 0 || !cellphoneNumber.StartsWith("09"))
                    errorList.Add(ShaparakError.Set(ShaparkErrorCode.IncorrectlogicalFormat, "cellphoneNumber", "Incorrect logical format of submitted data", cellphoneNumber));

            }

            if (string.IsNullOrWhiteSpace(sourcePAN))
                errorList.Add(ShaparakError.Set(ShaparkErrorCode.NotSendRequiredField, "sourcePAN", "Do not send the value for the required field"));
            else
            {
                if (sourcePAN?.Length < 16 || sourcePAN?.Length > 19)
                    errorList.Add(ShaparakError.Set(ShaparkErrorCode.DataOutsideRange, "sourcePAN", "Data outside the acceptable range", sourcePAN));
                if (sourcePAN.ToSafeLong() == 0)
                    errorList.Add(ShaparakError.Set(ShaparkErrorCode.IncorrectlogicalFormat, "sourcePAN", "Incorrect logical format of submitted data", sourcePAN));
                if (!sourcePAN.StartsWith(dispatcherMessage.ApiOptions["FirstBin"]) &&
                    !sourcePAN.StartsWith(dispatcherMessage.ApiOptions["SecondBin"]) &&
                    !edqamBins.Any(x => sourcePAN.StartsWith(x)))
                    errorList.Add(ShaparakError.Set(ShaparkErrorCode.MismatchDataServiceContract, "sourcePAN", "Non-compliance of the provided data with the service contracts", sourcePAN));
            }

            return (errorList.Any(), errorList);
        }
    }
}
