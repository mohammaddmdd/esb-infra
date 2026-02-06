namespace Mediator.Core.CreateToGrantLoan.Models
{
    public class CheckListItemsModel
    {
        public string InstallmentCount { get; set; }
        public string InstallmentPeriod { get; set; }
        public string PeriodDate { get; set; }
        public string PeriodInterest { get; set; }
        public string PeriodAmount { get; set; }
        public string Guarantor { get; set; }
        public string GuaranteePercent { get; set; }
        public string AssuranceSerial { get; set; }
        public string AssuranceUsedCost { get; set; }
        public string PeriodIncomeAmount { get; set; }
        public string PeriodIncomeIndex { get; set; }
        public string IncomeInstallmentCount { get; set; }
        public string IncomeRate { get; set; }
        public string NonCashIncomeAmount { get; set; }
    }
}