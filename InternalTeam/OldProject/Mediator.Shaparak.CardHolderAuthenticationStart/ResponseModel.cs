using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Shaparak.CardHolderAuthenticationStart
{
    public class ShaparakResponseModel
    {
        public int StatusCode { get; set; }
        public ShaparakResponse Response { get; set; }

        public static ShaparakResponseModel SetFailedModel(ShaparakRequestModel reqModel, IReadOnlyList<ShaparakError> errors)
        {
            if (errors == null || !errors.Any() || reqModel == null)
                return null;
            return new ShaparakResponseModel
            {
                StatusCode = 200,
                Response = ShaparakResponse.SetFailedModel(reqModel, errors)
            };
        }
    }

    public class ShaparakResponse
    {
        public ShaparakResponse()
        {
            RegistrationDate = (DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds.ToString();
        }
        public string TrackingNumber { get; set; }
        public string RegistrationDate { get; set; }
        public CustomerType? PersonalityType { get; set; }
        public string NationalId { get; set; }
        //Success value 1 Failed value 2
        public ShaparakStatus Status { get; set; }
        public IEnumerable<ShaparakError> Errors { get; set; }

        public static ShaparakResponse SetFailedModel(ShaparakRequestModel reqModel, IReadOnlyList<ShaparakError> errors)
        {
            if (errors == null || !errors.Any() || reqModel == null)
                return null;
            return new ShaparakResponse
            {
                TrackingNumber=reqModel.trackingNumber,
                Status = ShaparakStatus.Failed,
                Errors = errors
            };
        }
    }

    public class ShaparakError
    {
        //null value 1  InputDataWrong 2 Other 13
        public ShaparkErrorCode ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public string ReferenceName { get; set; }
        public string OriginalValue { get; set; }
        public string ExtraData { get; set; }

        public static ShaparakError SetInvalidvalueModel(string referenceName, string errorDesc = "Invalid value")
        {
            return new ShaparakError
            {
                ErrorCode = ShaparkErrorCode.Invalidvalue,
                ErrorDescription = errorDesc,
                ReferenceName = referenceName
            };
        }

        public static ShaparakError SetInputDataWrongModel(string referenceName,string errorDesc= "input data is wrong")
        {
            return new ShaparakError
            {
                ErrorCode = ShaparkErrorCode.InputDataWrong,
                ErrorDescription = errorDesc,
                ReferenceName = referenceName
            };
        }
    }

    public enum CustomerType
    {
        RealCustomer, LegalCustomer, ForeignRealCustomer, ForeignLegalCustomer
    }

    public enum ShaparakStatus
    {
        Success=1,Failed=2
    }

    public enum ShaparkErrorCode
    {
        Invalidvalue = 1, InputDataWrong = 2, Other = 13
    }
}
