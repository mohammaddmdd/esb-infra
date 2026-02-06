using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Models
{
    public class UnsuccessExpectedResult : ExpectedResult
    {
        public object ResultData { get; set; }
        public static UnsuccessExpectedResult Create()
        {
            return new UnsuccessExpectedResult
            {
                IsSuccess = false,
                Message = "اطلاعات کارت وارد شده نامعتبر است",
                RsCode = RsCodeResource.NotApproval.ToSafeInt(),
                ResultData=null
            };
        }
    }
}
