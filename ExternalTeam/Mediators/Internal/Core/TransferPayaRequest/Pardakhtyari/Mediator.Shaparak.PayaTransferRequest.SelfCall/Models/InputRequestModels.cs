using System.Linq;
using System.Collections.Generic;

namespace Mediator.Shaparak.PayaTransferRequest.SelfCall.Models
{
    public class InputRequest
    {
        public string SourceIban { get; set; }

        public string TransferType { get; set; }

        public string TransactionDate { get; set; }

        public string TrackingNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public string Amount { get; set; }

        public string DestinationIban { get; set; }

        public string OwnerName { get; set; }

        public string OwnerNationalId { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }        

        public static bool CheckExistIBAN(List<InputValidation> validationList, string propertyName)
        {
            var isExistIBAN = validationList.Any(item => (item.ParamName + (string.IsNullOrWhiteSpace(item.ParamValue) ? string.Empty : " : " + item.ParamValue)).Contains(propertyName));
            return isExistIBAN;
        }
        
        public class InputValidation
        {
            public string ParamName { get; set; }
            public string ParamValue { get; set; }
            public string Message { get; set; }
            public int ErrorCode { get; set; }
            public static InputValidation Create(string paramName, string paramValue, string message, int errorCode)
            {
                return new InputValidation
                {
                    ErrorCode = errorCode,
                    ParamName = paramName,
                    ParamValue = paramValue,
                    Message = message
                };
            }
        }
    }
}
