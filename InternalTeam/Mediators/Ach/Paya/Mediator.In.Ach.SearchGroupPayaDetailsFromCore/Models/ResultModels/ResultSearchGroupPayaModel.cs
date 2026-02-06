using Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Models.ResponseModels;

namespace Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Models.ResultModels
{
    internal class ResultSearchGroupPaya
    {
        public string EndNew { get; set; }

        public string Amount { get; set; }

        public string DestinationIban { get; set; }

        public string TransactionId { get; set; }

        public string NewFormatState { get; set; }

        public string IsSuccess { get; set; }

        public string SrcTMBillNumber { get; set; }

        public static ResultSearchGroupPaya Create(ResponseSearchAsyncGroupCTServiceVO data)
        {
            if (data == null)
                return null;

            return new ResultSearchGroupPaya()
            {
                Amount = data.Amount,
                DestinationIban = data.Accsheb,
                EndNew = data.EndNew,
                IsSuccess = data.IsSuccess,
                NewFormatState = data.NewFormatState,
                TransactionId = data.TransactionId,
                SrcTMBillNumber = data.SrcTMBillNumber

            };
        }
    }
}