namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Models
{

    public class Result
    {
        public string FileStatus { get; set; }
        public string Number { get; set; }
    }
    public class ResultDataModelTest : Result
    {
        public string Title { get; set; }
        public string InstallmentCount { get; set; }
        public string CurrencyName { get; set; }
        public string DebtAmount { get; set; }
        public string RemainingMainAmount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNumber { get; set; }
        public string FileState { get; set; }
        public string CurrencySwiftCode { get; set; }
    }
}