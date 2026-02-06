using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.VerifyPayaAndSatnaRegister.Start.Models
{

    public class ExtraValueModel
    {
        public string TransactionId { get; set; }
        public bool? IsAsync { get; set; } = false;

        public string TransactionKind { get; set; }

        public static string Create(string TransactionId, string TransactionKind, bool? IsAsync = null)
        {
            return new ExtraValueModel
            {
                TransactionKind = TransactionKind,
                TransactionId = TransactionId,
                IsAsync = IsAsync,

            }.ToJson();
        }
    }
}
