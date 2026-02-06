using Mediator.Ex.Safteh.RequestFinalize.Result.Models.SubModels;

namespace Mediator.Ex.Safteh.RequestFinalize.Result.Models
{
    public class OutputRequest
    {
        public string TransactionId { get; set; }

        public bool IsAsync { get; set; }

        internal static OutputRequest Set(TransactionModel trxModel)
        {
            if (trxModel == null)
                return null;

            return new OutputRequest()
            {
                TransactionId = trxModel.TransactionId,
                IsAsync = true
            };
        }
    }
}
