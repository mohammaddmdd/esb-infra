using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Shaparak.CardHolderAuthenticationStart
{
  public class ShaparakResponse
    {
        public ShaparakResponse()
        {
            registrationDate = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1,0,0,0,0)).TotalMilliseconds).ToString();
        }
        public string trackingNumber { get; set; }
        public string registrationDate { get; set; }
        public CustomerType? personalityType { get; set; }
        public string nationalId { get; set; }
        //Success value 1 Failed value 2
        public ShaparakStatus status { get; set; }
        public IEnumerable<ShaparakError> errors { get; set; }

        public static ShaparakResponse SetFailedModel(ShaparakRequestModel reqModel, IReadOnlyList<ShaparakError> errors)
        {
            if (errors == null || !errors.Any() || reqModel == null)
                return null;
            return new ShaparakResponse
            {
                trackingNumber=reqModel.trackingNumber,
                status = ShaparakStatus.Failed,
                errors = errors
            };
        }
    }

    public class ShaparakError
    {
        //null value 1  InputDataWrong 2 Other 13
        public ShaparkErrorCode errorCode { get; set; }
        public string errorDescription { get; set; }
        public string referenceName { get; set; }
        public string originalValue { get; set; }
        public string extraData { get; set; }


        public static ShaparakError Set(ShaparkErrorCode errorCode,string referenceName, string errorDesc = "",string originalValue="")
        {
            return new ShaparakError
            {
                errorCode = errorCode,
                errorDescription = errorDesc,
                referenceName = referenceName,
                originalValue= originalValue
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
       GeneralError=0, NotSendRequiredField = 1, IncorrectlogicalFormat = 2, SendDuplicateData = 3, MismatchBetweenData = 4, MismatchDataServiceContract=5,
       LackOfData = 6, LackOfResources=7, LackOfServiceAccess=8, ImpossibilityOfWithdrawalDeposit=9, NotPossibleCallServiceTemporarily=10,
       InternalServerSystemError=11, TemporaryLackOfAccessExternalService=12, NoResponseExternalService=13, ResubmitRequest=14,
       UnableProvideRequested=15, SecurityError=16, DataOutsideRange=17, InactiveReference=18, ReferenceExpiration=19
    }
}
