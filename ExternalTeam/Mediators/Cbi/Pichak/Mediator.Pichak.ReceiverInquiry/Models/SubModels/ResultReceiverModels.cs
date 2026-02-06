using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.Pichak.ReceiverInquiry.Models.SubModels
{
    public class IResultReceiver
    {
        public string ReceiverName { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public string InquiryResult { get; set; }
    }
    public class ResultReceiver : IResultReceiver
    {

        public static async Task<ResultReceiver> Create(IRequestManager requestManager, PichakResponseReceiver response)
        {
            if (response is null)
                return null;
            var msg = await requestManager.GetThirdPartyResultMessages("Pichak", response.InquiryResult);
            return new ResultReceiver
            {
                ReceiverName = response.ReceiverName,
                IdCode = response.IdCode,
                IdType = response.IdType,
                InquiryResult = msg.FaMessage
            };
        }
    }
    public class ResultReceiverWithInquiryResultCode : IResultReceiver
    {
        public string InquiryResultCode { get; set; }

        public static async Task<ResultReceiverWithInquiryResultCode> Create(IRequestManager requestManager, PichakResponseReceiver receiver)
        {
            if (receiver == null)
                return null;

            var msg = await requestManager.GetThirdPartyResultMessages("Pichak", receiver.InquiryResult);
            return new ResultReceiverWithInquiryResultCode
            {
                ReceiverName = receiver.ReceiverName,
                IdCode = receiver.IdCode,
                IdType = receiver.IdType,
                InquiryResult = msg.FaMessage,
                InquiryResultCode = msg.RsCode != 1 ? msg.RsCode.ToString() : null
            };
        }
    }
}
