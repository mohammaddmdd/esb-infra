using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class DetailPaymentResponse
    {
        [JsonProperty("initialPayment")]
        public bool? InitialPayment { get; init; }

        [JsonProperty("creditStatus")]
        public string CreditStatus { get; init; }

        [JsonProperty("totalAmount")]
        public long? TotalAmount { get; init; }


        [JsonProperty("transactions")]
        public List<DetailPaymentTransactionResponse> Transactions { get; init; }

    }

    public class DetailPaymentResult
    {

        public bool? InitialPayment { get; init; }

        public string CreditStatus { get; init; }

        public long? TotalAmount { get; init; }

        public List<DetailPaymentTransactionResult> Transactions { get; init; }

        public static DetailPaymentResult Create(DetailPaymentResponse detailPayment)
        {
            if (detailPayment is null)
                return null;
            return new DetailPaymentResult
            {
                InitialPayment = detailPayment.InitialPayment,
                CreditStatus = detailPayment.CreditStatus,
                TotalAmount = detailPayment.TotalAmount,
                Transactions = detailPayment.Transactions.AnyNotNull() ? detailPayment.Transactions.Select(DetailPaymentTransactionResult.Create).ToList() : null
            };
        }
    }
}
