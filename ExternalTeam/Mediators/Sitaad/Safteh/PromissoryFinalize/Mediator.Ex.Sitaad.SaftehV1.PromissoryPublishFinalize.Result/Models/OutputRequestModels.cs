using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Models
{
    public class OutputRequest
    {
        public string TransactionId { get; set; }

        public bool IsAsync { get; set; }

        internal static OutputRequest Set(TransactionInputRequest trxModel, string isSyncSatna)
        {
            if (trxModel == null)
                return null;

            return new OutputRequest()
            {
                TransactionId = trxModel.TransactionId,
                IsAsync = isSyncSatna.ToSafeBool()
            };
        }
    }
}
