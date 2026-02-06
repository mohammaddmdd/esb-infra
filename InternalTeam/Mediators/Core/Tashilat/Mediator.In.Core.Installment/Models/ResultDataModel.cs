using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.Installment.Models
{
    public class ResultDataModel
    {
        public string Kind { get; set; }
        public int RequestedDuration { get; set; }
        public decimal RequestedAmount { get; set; }
        public string StartDate { get; set; }
        public string State { get; set; }
        public int StateNumber { get; set; }
        public string NextDateOfInstallment { get; set; }
        public List<InstallmentInfo> Installments { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string RequestDate { get; set; }
        public string RespiteSerial { get; set; }
        public string EndDate { get; set; }
        public int InstallmentsCount { get; set; }
        public AmountInfo MainAmount { get; set; }
        public AmountInfo RemainAmount { get; set; }

        public static ResultDataModel Create(SearchLoanFileVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Kind = responseModel.LoanTypeName,
                RequestedDuration = responseModel.RequestedDuration,
                RequestedAmount = responseModel.RequestedAmount,
                StartDate = responseModel.GrantDate,
                State = responseModel.FileState,
                StateNumber = GetLoanStateNumber(responseModel.FileState),
                NextDateOfInstallment = responseModel.DeliveryDateFirstUnPayedInstallment,
                Installments = responseModel.Installments?.Select(installment => new InstallmentInfo
                {
                    DateOfInstallment = installment.DeliveryDate,
                    Amount = (decimal)installment.Amount,
                    InterestAmount = (decimal)installment.Interest,
                    MainAmount = (decimal)(installment.Amount - installment.Interest),
                    TotalRemain = responseModel.DebtAmount,
                    IsDelayedPayment = installment.IsAfterDelivery || installment.IsDoubtful || installment.IsOverUsance || installment.IsPostPoned,
                    RemainPenalty = (decimal)installment.Penalty,
                    MainPenalty = (decimal)installment.InstallmentPenalty,
                    Status = GetInstallmentStatus(installment),
                    InstallmentPayments = installment.InstallmentPayments?.Select(payment => new InstallmentPaymentInfo
                    {
                        Amount = payment.Amount,
                        Interest = payment.Interest,
                        Penalty = payment.Penalty,
                        Date = payment.Date
                    }).ToList()
                }).ToList(),
                Number = responseModel.Number,
                Name = responseModel.Title,
                RequestDate = responseModel.RequestDate,
                RespiteSerial = responseModel.RespiteSerial ?? string.Empty,
                EndDate = responseModel.endDate,
                InstallmentsCount = responseModel.InstallmentCount,
                MainAmount = new AmountInfo
                {
                    Amount = responseModel.ApprovedAmount,
                    CurrencySwiftCode = responseModel.CurrencySwiftCode,
                    CurrencyName = responseModel.CurrencyName,
                },
                RemainAmount = new AmountInfo
                {
                    Amount = responseModel.DebtAmount,
                    CurrencySwiftCode = responseModel.CurrencySwiftCode,
                    CurrencyName = responseModel.CurrencyName,
                },

            };
        }

        public class AmountInfo
        {
            public decimal Amount { get; set; }
            public string CurrencySwiftCode { get; set; }
            public string CurrencyIsoCode { get; set; }
            public string CurrencyName { get; set; }

            public AmountInfo()
            {
            }

            public AmountInfo(string swiftCode, decimal amount)
            {
                Amount = amount;
                CurrencySwiftCode = swiftCode;
                CurrencyIsoCode = GetIsoCode(swiftCode);
                CurrencyName = GetCurrencyNameBySwiftCode(swiftCode);
            }

            private string GetIsoCode(string swiftCode)
            {
                switch (swiftCode)
                {
                    case "IRR": return "364";
                    case "IRRM": return "364M";
                    case "GBP": return "826";
                    case "GBPM": return "826M";
                    case "EUR": return "978";
                    case "EURM": return "978M";
                    case "AED": return "784";
                    case "AEDM": return "784M";
                    case "CHF": return "756";
                    case "CHFM": return "756M";
                    case "CAD": return "124";
                    case "CADM": return "124M";
                    case "SEK": return "1752";
                    case "SEKM": return "1752M";
                    case "AUD": return "30";
                    case "AUDM": return "30M";
                    case "JPY": return "392";
                    case "JPYM": return "392M";
                    case "USD": return "840";
                    case "USDM": return "840M";
                    case "BHD": return "48";
                    case "BHDM": return "48M";
                    case "QAR": return "634";
                    case "QARM": return "634M";
                    case "CNY": return "156";
                    case "CNYM": return "156M";
                    case "KRW": return "410";
                    case "KRWM": return "410M";
                    case "TRL": return "792";
                    case "TRLM": return "792M";
                    case "INR": return "356";
                    case "INRM": return "356M";
                    case "RUB": return "643";
                    case "RUBM": return "643M";
                    case "OMR": return "512";
                    case "OMRM": return "512M";
                    default: return "NONE";
                }
            }

            private string GetCurrencyNameBySwiftCode(string swiftCode)
            {
                switch (swiftCode.ToUpper())
                {
                    case "IRR": return "ريال";
                    case "IRRM": return "ریال مبادله ای";
                    case "GBP": return "پوند انگليس";
                    case "GBPM": return "پوند انگلیس مبادله ای";
                    case "EUR": return "يورو";
                    case "EURM": return "یورو مبادله ای";
                    case "AED": return "درهم امارات";
                    case "AEDM": return "درهم امارات مبادله ای";
                    case "CHF": return "فرانك سوئيس";
                    case "CHFM": return "فرانک سوئیس مبادله ای";
                    case "CAD": return "دلار كانادا";
                    case "CADM": return "دلار کانادا مبادله ای";
                    case "SEK": return "كرون سوئد";
                    case "SEKM": return "کرون سوئد مبادله ای";
                    case "AUD": return "دلار پاياپاي آسيايي";
                    case "AUDM": return "دلار پایاپای آسیایی مبادله ای";
                    case "JPY": return "ين ژاپن";
                    case "JPYM": return "ین ژاپن مبادله ای";
                    case "USD": return "دلار آمريكا";
                    case "USDM": return "دلار آمریکا مبادله ای";
                    case "BHD": return "دينار بحرين";
                    case "BHDM": return "دینار بحرین مبادله ای";
                    case "QAR": return "ريال قطر";
                    case "QARM": return "ریال قطر مبادله ای";
                    case "CNY": return "یوان چین";
                    case "CNYM": return "یوان چین مبادله ای";
                    case "KRW": return "وون کره";
                    case "KRWM": return "وون کره مبادله ای";
                    case "TRL": return "لیر ترکیه";
                    case "TRLM": return "لیر ترکیه مبادله ای";
                    case "INR": return "روپیه هند";
                    case "INRM": return "روپیه هند مبادله ای";
                    case "RUB": return "روبل روسیه";
                    case "RUBM": return "روبل روسیه مبادله ای";
                    case "OMR": return "ریال عمان";
                    case "OMRM": return "ریال عمان مبادله ای";
                    default: return "";
                }
            }
        }

        public class InstallmentInfo
        {
            public string DateOfInstallment { get; set; }
            public decimal Amount { get; set; }
            public decimal InterestAmount { get; set; }
            public decimal MainAmount { get; set; }
            public decimal TotalRemain { get; set; }
            public bool IsDelayedPayment { get; set; }
            public decimal RemainPenalty { get; set; }
            public decimal MainPenalty { get; set; }
            public string Status { get; set; }
            public string LifeInsurance { get; set; }
            public string RemainingAmount { get; set; }
            public List<InstallmentPaymentInfo> InstallmentPayments { get; set; }
        }

        public class InstallmentPaymentInfo
        {
            public decimal Amount { get; set; }
            public decimal Interest { get; set; }
            public decimal Penalty { get; set; }
            public string Date { get; set; }
            public string PaymentForType { get; set; }
        }

        private static int GetLoanStateNumber(string state)
        {
            int number = 0;
            switch (state)
            {
                case "درخواست تسهيلات":
                    number = 1;
                    break;
                case "تصويب تسهيلات":
                    number = 2;
                    break;
                case "دريافت وثايق":
                    number = 3;
                    break;
                case "صدور قرارداد":
                    number = 4;
                    break;
                case "دريافت سهم الشرکه":
                    number = 5;
                    break;
                case "تکميل پرونده":
                    number = 6;
                    break;
                case "پرداخت تسهيلات":
                    number = 7;
                    break;
                case "پرداخت پيش پرداخت":
                    number = 8;
                    break;
                case "دريافت پيش دريافت":
                    number = 9;
                    break;
                case "تسويه شده":
                    number = 10;
                    break;
                case "باطل شده":
                    number = 11;
                    break;
            }

            return number;
        }

        private static string GetInstallmentStatus(InstallmentVO installmentVO)
        {
            string status = string.Empty;

            if (installmentVO.IsAfterDelivery)
                status += "پس از سررسید، ";
            if (installmentVO.IsDoubtful)
                status += "مشکوک به وصول، ";
            if (installmentVO.IsOverUsance)
                status += "سررسید گذشته، ";
            if (installmentVO.IsPostPoned)
                status += "معوق، ";
            if (installmentVO.IsPayed)
                status += "پرداخت شده، ";

            if (status.Length > 0)
                status = status.Remove(status.Length - 2);

            return status;
        }
    }
}
