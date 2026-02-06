using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResultModelBuilders
{
    public class ResultSearchGroupPaya
    {
        public string EndNew { get; set; }

        public string Amount { get; set; }

        public string DestinationIban { get; set; }

        public string TransactionId { get; set; }

        public string NewFormatState { get; set; }

        public string IsSuccess { get; set; }

        public static ResultSearchGroupPaya Create(ResponseSearchAsyncGroupCTServiceVO data)
        {
            return new ResultSearchGroupPaya()
            {
                Amount = data.Amount,
                DestinationIban = data.Accsheb,
                EndNew = data.EndNew,
                IsSuccess = data.IsSuccess,
                NewFormatState = data.NewFormatState,
                TransactionId = data.TransactionId
            };
        }
    }
}