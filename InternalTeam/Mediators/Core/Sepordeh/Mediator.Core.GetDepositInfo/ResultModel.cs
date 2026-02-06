namespace Mediator.Core.GetDepositInfo
{
    public class ResultModel
    {

        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string CurrencyName { get; set; }
        public string CurrencyISOCode { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string DepositName { get; set; }
        public string DepositNumber { get; set; }
        public string DepositTypeNum { get; set; }
        public string DepositTypeTitle { get; set; }
        public string DepositTypeKind { get; set; }
        public bool IsSpecial { get; set; }
        public bool WithdrawRight { get; set; }
        public bool DepositRight { get; set; }
        public bool CanOverWithdraw { get; set; }
        public bool HasSupporter { get; set; }
        public bool CanOpenDeposit { get; set; }
        public bool IsExternal { get; set; }
        public string ParentNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNumber { get; set; }
        public string Portion { get; set; }
        public string CustomerType { get; set; }
        public string TypeCode { get; set; }
        public string SignType { get; set; }
        public string DepositOpeningDate { get; set; }
        public string DepositIsReal { get; set; }
        public string DepositSerialNumber { get; set; }
        public string DepositBranchCode { get; set; }
        public string Iban { get; set; }
        public string MainCustomerNumber { get; set; }
        public string FullHolderCustomerNumber { get; set; }
    }

}
