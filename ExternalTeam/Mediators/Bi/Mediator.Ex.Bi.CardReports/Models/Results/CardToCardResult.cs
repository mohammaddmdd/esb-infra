using Mediator.Ex.Bi.CardReports.Models.Responses;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class CardToCardResult : ResultData
    {

        [Description("شماره کارت مقصد")]
        public string DestinationCardNumber { get; set; }

        [Description("نام دارنده کارت مقصد")]
        public string DestinationCardNumberHolderName { get; set; }

        [Description("شماره کارت مبدا")]
        public string SourceCardNumber { get; set; }


        internal static List<ResultData> Create(CardToCardData[] cardToCards)
        {
            if (cardToCards == null || !cardToCards.Any()) return null;
            var result = new List<ResultData>();
            foreach (var cardToCard in cardToCards)
            {
                result.Add(new CardToCardResult
                {
                    Amount = cardToCard.Amount,
                    DestinationCardNumber = cardToCard.DestinationCardNumber,
                    DestinationCardNumberHolderName = cardToCard.DestinationCardNumberHoldername,
                    IsSuccess = cardToCard.IsSuccessName,
                    ReferenceNumber = cardToCard.ReferenceNumber,
                    SequenceNumber = cardToCard.SequenceNumber,
                    SourceCardNumber = cardToCard.SourceCardNumber,
                    TerminalType = cardToCard.TerminalTypeName,
                    TransactionDate = cardToCard.TransactionDate,
                    TransactionType = cardToCard.TransactionTypeName,
                });
            }
            return result;
        }
    }
}
