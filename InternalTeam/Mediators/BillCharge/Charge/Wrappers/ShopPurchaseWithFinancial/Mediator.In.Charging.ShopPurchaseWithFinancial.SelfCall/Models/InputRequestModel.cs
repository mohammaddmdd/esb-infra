namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public string Guid { get; set; }
    }
}
