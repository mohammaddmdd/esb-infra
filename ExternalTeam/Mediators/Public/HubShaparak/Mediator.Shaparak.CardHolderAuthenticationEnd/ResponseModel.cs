using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Shaparak.CardHolderAuthenticationEnd
{
 public class ShaparakResponse
    {
        public ShaparakResponse()
        {
            registrationDate = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds).ToString();
            personalityType = null;
        }
        public string trackingNumber { get; set; }
        public string registrationDate { get; set; }
        public CustomerType? personalityType { get; set; }
        public string nationalId { get; set; }
        //Success value 1 Failed value 2
        public ShaparakStatus status { get; set; }
        public IEnumerable<ShaparakError> errors { get; set; }

        public static ShaparakResponse SetSuccessModel(GeneralRequestModel reqModel)
        {
            if (reqModel == null)
                return null;
            return new ShaparakResponse
            {
                trackingNumber = reqModel.TransactionId,
                personalityType= reqModel.CustomerType,
                nationalId=reqModel.NationalId,
                status = ShaparakStatus.Success
            };
        }

        public static ShaparakResponse SetFailedModel(GeneralRequestModel reqModel, ShaparkErrorCode errorCode, string referenceName, string errorDesc)
        {
            if (reqModel == null)
                return null;
            return new ShaparakResponse
            {
                trackingNumber = reqModel.TransactionId,
                status = ShaparakStatus.Failed,
                personalityType = reqModel.CustomerType,
                nationalId = reqModel.NationalId,
                errors = ShaparakError.Set(reqModel,errorCode, referenceName, errorDesc)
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

        public static IReadOnlyList<ShaparakError> Set(GeneralRequestModel reqModel, ShaparkErrorCode errorCode, string referenceName, string errorDesc)
        {
            var errorList = new List<ShaparakError>
            {
                new ShaparakError
                {
                    errorCode =errorCode,
                    errorDescription = errorDesc,
                    referenceName = referenceName,
                    originalValue = reqModel.MobileNumber
                }
            };

            return errorList;
        }
    }

    public enum CustomerType
    {
        RealCustomer, LegalCustomer, ForeignRealCustomer, ForeignLegalCustomer
    }

    public enum ShaparakStatus
    {
        Success = 1, Failed = 2
    }

    public enum ShaparkErrorCode
    {
        GeneralError = 0, NotSendRequiredField = 1, IncorrectlogicalFormat = 2, SendDuplicateData = 3, MismatchBetweenData = 4, MismatchDataServiceContract = 5,
        LackOfData = 6, LackOfResources = 7, LackOfServiceAccess = 8, ImpossibilityOfWithdrawalDeposit = 9, NotPossibleCallServiceTemporarily = 10,
        InternalServerSystemError = 11, TemporaryLackOfAccessExternalService = 12, NoResponseExternalService = 13, ResubmitRequest = 14,
        UnableProvideRequested = 15, SecurityError = 16, DataOutsideRange = 17, InactiveReference = 18, ReferenceExpiration = 19
    }
}
