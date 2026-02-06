using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Models
{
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
