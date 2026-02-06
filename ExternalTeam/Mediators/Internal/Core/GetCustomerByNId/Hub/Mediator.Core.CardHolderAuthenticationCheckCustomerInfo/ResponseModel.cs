using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.CardHolderAuthenticationCheckCustomerInfo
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
                status = ShaparakStatus.Success,
                nationalId = reqModel.NationalId,
                personalityType = CustomerType.RealCustomer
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
                nationalId= reqModel.NationalId,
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

        public static IReadOnlyList<ShaparakError> Set(GeneralRequestModel reqModel,ShaparkErrorCode errorCode, string referenceName, string errorDesc)
        {
            var errorList = new List<ShaparakError>
            {
                new ShaparakError
                {
                    errorCode =errorCode,
                    errorDescription = errorDesc,
                    referenceName = referenceName,
                    originalValue=reqModel.MobileNumber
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

    public interface IGeneralResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class GeneralResponseModel : IGeneralResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

        public static IGeneralResponseModel Set(Message message, GeneralRequestModel generalRequestModel)
        {
            if (message == null || generalRequestModel==null)
                return null;
            return new GeneralResponseModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(generalRequestModel)
            };
        }
    }

    public class ResultData
    {
        public ResultData()
        {
            TransactionDate = ((long)(DateTime.Now - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds).ToString();
            CustomerType = null;
        }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public CustomerType? CustomerType { get; set; }
        public string NationalId { get; set; }

        public static ResultData Set(GeneralRequestModel generalRequestModel)
        {
            if (generalRequestModel == null)
                return null;
            return new ResultData
            {
                TransactionId = generalRequestModel.TransactionId,
                NationalId=generalRequestModel.NationalId
            };
        }
    }

    public class PreviousStepResponse
    {
        public int RsCode { get; set; }
    }
}
