namespace Mediator.In.Sayah.AddAccountOwnerV2.GetCustomerDepositsInfoByNationalCode.Models
{
    public class GetCustomerDepositsInfoResultDataModel
    {
        public string CustomerNumber { get; set; }
        public bool? RealCustomer { get; set; }
        public List<DepositInfoResult> DepositInfo { get; set; }
    }
    public class DepositInfoResult
    {
        public string DepositNumber { get; set; }
        public string DepositTitle { get; set; }
        public string DepositTypeTitle { get; set; }
        public string Iban { get; set; }
        public DepositCurrencyInfo DepositCurrencyInfo { get; set; }
    }

    public class DepositCurrencyInfo
    {
        public string CurrencyName { get; set; }
        public string SwiftCode { get; set; }
        public string State { get; set; }
        public string WithdrawAmount { get; set; }
        public bool? WithdrawRight { get; set; }
        public bool? DepositRight { get; set; }
    }
}
