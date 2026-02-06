using Mediator.Dgt.ModernBanking.TelephoneBank.SendCallOtp.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendCallOtp.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public static ResultData Create(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = data.IssueNumber.ToSafeString()
            };
        }
    }
}