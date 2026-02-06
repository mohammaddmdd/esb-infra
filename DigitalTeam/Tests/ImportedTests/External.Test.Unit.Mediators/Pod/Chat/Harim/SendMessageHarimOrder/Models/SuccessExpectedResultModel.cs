using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Models;

namespace Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Models
{
    public class SuccessExpectedResult : ExpectedResult
    {
        public SuccessResultModel ResultData { get; set; }
        public static SuccessExpectedResult Create(GenerateOtpResponse validOtpModel)
        {
            if (validOtpModel == null)
            {
                return null;
            }
            return new SuccessExpectedResult
            {
                IsSuccess = true,
                Message = "عمليات با موفقيت انجام شد",
                RsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ResultData = SuccessResultModel.Create(validOtpModel)
            };
        }
    }

    public class SuccessResultModel
    {
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }

        internal static SuccessResultModel Create(GenerateOtpResponse validOtpModel)
        {
            if (validOtpModel == null)
            {
                return null;
            }
            return new SuccessResultModel
            {
                MobileNumber = validOtpModel.MobileNumber,
                OtpTimeout = validOtpModel.OtpTimeout,
            };
        }
    }
}
