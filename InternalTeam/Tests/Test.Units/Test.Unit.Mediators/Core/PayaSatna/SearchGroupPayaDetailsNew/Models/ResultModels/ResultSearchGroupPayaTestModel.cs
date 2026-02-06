using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models.ResultModels
{
    public class ResultSearchGroupPayaTest
    {
        public string EndNew { get; set; }

        public string Amount { get; set; }

        public string DestinationIban { get; set; }

        public string TransactionId { get; set; }

        public string NewFormatState { get; set; }

        public string IsSuccess { get; set; }

        public static ResultSearchGroupPayaTest Create(ResponseSearchAsyncGroupCTServiceVOTest data)
        {
            if (data == null)
                return null;

            return new ResultSearchGroupPayaTest()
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