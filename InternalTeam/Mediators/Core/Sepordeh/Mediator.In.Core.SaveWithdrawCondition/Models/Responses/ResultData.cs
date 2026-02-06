namespace Mediator.In.Core.SaveWithdrawCondition.Models.Responses
{
    public class ResultData
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string SignatureFormula { get; set; }
        public string StartDate { get; set; }
        public string DepositNumber { get; set; }
        public Dictionary<string, string> Signatures { get; set; }
        public FormulaSignatureExtraInfoModel[] FormulaSignatureExtraInfos { get; set; }
    }

    public class FormulaSignatureExtraInfoModel
    {
        public string Id { get; set; }

        public string Description { get; set; }

        public string SignatureFormula { get; set; }

        public string AmountFrom { get; set; }

        public string AmountTo { get; set; }

        public string FormularizedSignatureId { get; set; }

        public Dictionary<string, string> Signatures { get; set; }
    }
}
