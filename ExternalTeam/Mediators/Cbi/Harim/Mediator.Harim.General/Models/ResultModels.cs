
using Mediator.Harim.General.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Harim.General.Models
{
    public interface IResult { }
    public class MainResult: IResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public static MainResult CreateUnsuccess(Message message)
        {
            if (message == null)
                return null;
            return new MainResult
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
   
    public class Result : MainResult, IResult
    {
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }
        public static Result Create(Message message, string mobileNumber = null, string dataValidUntilTimestamp = null, string otp = null)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                MobileNumber = !string.IsNullOrWhiteSpace(mobileNumber) ? mobileNumber : string.Empty,
                OtpTimeout = !string.IsNullOrWhiteSpace(dataValidUntilTimestamp) ? dataValidUntilTimestamp : string.Empty,
                Otp = !string.IsNullOrWhiteSpace(otp) ? otp : string.Empty
            };
        }
    }
    public class AcquiryTosanResult
    {
        public bool IsSuccess{ get; set; }
        public string Message { get; set; }
        public int Rscode { get; set; }
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }
        public static AcquiryTosanResult Create(Message message, string mobileNumber = null, string dataValidUntilTimestamp = null, string otp = null)
        {
            if (message == null)
                return null;
            return new AcquiryTosanResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                Rscode = message.RsCode,
                MobileNumber = !string.IsNullOrWhiteSpace(mobileNumber) ? mobileNumber : string.Empty,
                OtpTimeout = !string.IsNullOrWhiteSpace(dataValidUntilTimestamp) ? dataValidUntilTimestamp : string.Empty,
                Otp = !string.IsNullOrWhiteSpace(otp) ? otp : string.Empty
            };
        }
    }
}
