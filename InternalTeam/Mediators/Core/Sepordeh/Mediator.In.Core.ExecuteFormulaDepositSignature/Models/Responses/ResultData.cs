namespace Mediator.In.Core.ExecuteFormulaDepositSignature.Models.Responses
{
    public class ResultData
    {
        public string DepositNumber { get; set; }
        public string Amount { get; set; }
        public string[] SelectedSignatures { get; set; }
        public string SelectedFormula { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; }
    }
}
