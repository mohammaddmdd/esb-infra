using Mediator.Harim.General.v2.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Harim.General.v2.Models
{
    public interface IResult {}
    public class MainResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
    public class Result : MainResult, IResult
    {
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }

        public static Result Create(Message message, string mobileNumber, string otpTimeout, string otp)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                MobileNumber = mobileNumber,
                OtpTimeout = otpTimeout,
                Otp = otp
            };
        }
    }
    public class UnsuccessResult : MainResult, IResult
    {
        public static UnsuccessResult Create(Message message)
        {
            return new UnsuccessResult
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
    public class AcquiryResult
    {
        public int Rscode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }

        public static AcquiryResult Create(Message message, string mobileNumber="", string otpTimeout = "", string otp = "")
        {
            if (message == null) return null;
            return new AcquiryResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Rscode = message.RsCode,
                Message = message.FaMessage,
                MobileNumber = mobileNumber,
                OtpTimeout = otpTimeout,
                Otp = otp
            };
        }
    }
}
