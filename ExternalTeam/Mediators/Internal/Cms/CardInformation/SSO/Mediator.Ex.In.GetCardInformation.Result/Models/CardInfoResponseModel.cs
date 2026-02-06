using System.Collections.Generic;

namespace Mediator.Ex.In.GetCardInformation.Result.Models
{
    public class CardInfoResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public CardInfoResultData ResultData { get; set; }
    }

    public class CardInfoResultData
    {
        public string CustomerFullName { get; set; }
        public string CardState { get; set; }
        public string MainAccountNumber { get; set; }
        public string AccountType { get; set; }
        public string NationalCode { get; set; }
        public string Mobile { get; set; }
        public string CardType { get; set; }
        public string CardOwnerCustomerNumber { get; set; }
        public string CardHolderCustomerNumber { get; set; }
        public List<SubAccountNumberData> SubAccountNumbers { get; set; }
    }

    public class SubAccountNumberData
    {
        public string SubAccountNumber { get; set; }
    }

}

