using System.Linq;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.Bi.CardReports.Models.Responses;


namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class CardToAccountResult : ResultData
    {

        [Description("شماره سپرده مقصد")]
        public string DestinationAccountNumber { get; set; }

        [Description("نام دارنده سپرده مقصد")]
        public string DestinationAccountNumberHolderName { get; set; }

        [Description("شماره کارت مبدا")]
        public string SourceCardNumber { get; set; }



        internal static List<ResultData> Create(CardToAccountData[] cardToAccounts)
        {
            if (cardToAccounts == null || !cardToAccounts.Any()) return null;
            var result = new List<ResultData>();
            foreach (var cardToAccount in cardToAccounts)
            {
                result.Add(new CardToAccountResult
                {
                    Amount = cardToAccount.Amount,
                    DestinationAccountNumber = cardToAccount.DestinationAccountNumber,
                    DestinationAccountNumberHolderName = cardToAccount.DestinationAccountNumberHoldername,
                    IsSuccess = cardToAccount.IsSuccessName,
                    ReferenceNumber = cardToAccount.ReferenceNumber,
                    SequenceNumber = cardToAccount.SequenceNumber,
                    SourceCardNumber = cardToAccount.SourceCardNumber,
                    TerminalType = cardToAccount.TerminalTypeName,
                    TransactionDate = cardToAccount.TransactionDate,
                    TransactionType = cardToAccount.TransactionTypeName,
                });
            }
            return result;
        }
    }
}
