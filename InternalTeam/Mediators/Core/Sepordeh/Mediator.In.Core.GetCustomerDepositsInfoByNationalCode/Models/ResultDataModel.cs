using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetCustomerDepositsInfoByNationalCode.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public bool? RealCustomer { get; set; }
        public List<DepositInfoResult> DepositInfo { get; set; }

        public static ResultDataModel Create(CustomerDepositInfoListVO response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CustomerNumber = response.CustomerDepositsInfoDTO?.CustomerNumber,
                RealCustomer = response.CustomerDepositsInfoDTO?.RealCustomer,
                DepositInfo = response.CustomerDepositsInfoDTO?.DepositInfo?.CustomerDepositInfoDTO?.Select(x => new DepositInfoResult
                {
                    DepositNumber = x.DepositNumber,
                    DepositTitle = x.DepositTitle,
                    DepositTypeTitle = x.DepositTypeTitle,
                    Iban = x.Iban,
                    DepositCurrencyInfo = new DepositCurrencyInfo
                    {
                        CurrencyName = x.DepositCurrencyDataInfoVO?.depositCurrencyDataInfoVO?.CurrencyName,
                        SwiftCode = x.DepositCurrencyDataInfoVO?.depositCurrencyDataInfoVO?.SwiftCode,
                        State = x.DepositCurrencyDataInfoVO?.depositCurrencyDataInfoVO?.State,
                        WithdrawAmount = x.DepositCurrencyDataInfoVO?.depositCurrencyDataInfoVO?.WithdrawAmount,
                        WithdrawRight = x.DepositCurrencyDataInfoVO?.depositCurrencyDataInfoVO?.WithdrawRight,
                        DepositRight = x.DepositCurrencyDataInfoVO?.depositCurrencyDataInfoVO?.DepositRight,
                    }
                }).ToList(),
            };
        }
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

