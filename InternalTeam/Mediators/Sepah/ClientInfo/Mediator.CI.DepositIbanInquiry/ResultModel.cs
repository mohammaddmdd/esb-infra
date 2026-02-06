using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CI.DepositIbanInquiry
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
    public class FaildeResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public static IResult Set(Message model)
        {
            if (model == null)
                return null;
            else
            {
                return new FaildeResult
                {
                    RsCode = model.RsCode,
                    Message = model.FaMessage,
                    IsSuccess = model.RsCode == 1
                };
            }
        }
    }
    public class SuccessResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultModel ResultData { get; set; }

        public static IResult Set(Message modelMessage, Response model)
        {
            if (model == null)
                return null;
            else
            {
                return new SuccessResult
                {
                    RsCode = modelMessage.RsCode,
                    Message = modelMessage.FaMessage,
                    IsSuccess = modelMessage.RsCode == 1,
                    ResultData = ResultModel.Set(model)
                };
            }
        }
    }
    public class ResultModel
    {
        public long PaymentCode { get; set; }
        public bool PaymentCodeValid { get; set; }
        public string ReferenceNumber { get; set; }
        public string RequestedIban { get; set; }
        public string AccountNumber { get; set; }
        public long AccountStatus { get; set; }
        public long PaymentID { get; set; }
        public bool PaymentIDValid { get; set; }
        public string AccountComment { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public static ResultModel Set(Response model)
        {
            if (model == null)
                return null;
            return new ResultModel
            {
                PaymentCode = model.paymentCode.ToSafeLong(),
                PaymentCodeValid = model.paymentCodeValid.ToLower() == "true",
                ReferenceNumber = model.referenceNumber,
                RequestedIban = model.requestedIban,
                AccountNumber = model.accountNumber,
                AccountStatus = model.accountStatus.ToSafeLong(),
                PaymentID = model.paymentID.ToSafeLong(),
                PaymentIDValid = model.paymentIDValid.ToLower()=="true",
                AccountComment = model.accountComment,
                FirstName = model?.accountOwner?.InquiryAccountOwnerVO.firstName,
                LastName = model?.accountOwner?.InquiryAccountOwnerVO.lastName
            };
        }
    }
}
