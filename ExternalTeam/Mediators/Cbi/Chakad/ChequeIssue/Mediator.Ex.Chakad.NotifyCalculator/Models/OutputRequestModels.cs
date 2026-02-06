using Mediator.Ex.Chakad.NotifyCalculator.Models.SubModels;

namespace Mediator.Ex.Chakad.NotifyCalculator.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string SayadNumber { get; set; }

        public static OutputRequest Create(string nationalCode, string sayadNumber)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) || string.IsNullOrWhiteSpace(sayadNumber))
                return null;

            return new OutputRequest
            {
                NationalCode = nationalCode,
                SayadNumber = sayadNumber
            };
        }
    }

    public class OutputRequestForCgw
    {
        public string NationalCode { get; set; }

        public string SayadNumber { get; set; }

        public int? RsCode { get; set; }

        public string Message { get; set; }

        public string ChakadCode { get; set; }

        public static OutputRequestForCgw Create(string nationalCode, string sayadNumber, string chakadCode, ChequeIssueResponse chequeIssueResponse)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) || string.IsNullOrWhiteSpace(sayadNumber))
                return null;

            return new OutputRequestForCgw
            {
                NationalCode = nationalCode,
                SayadNumber = sayadNumber,
                ChakadCode = chakadCode,
                RsCode = chequeIssueResponse.RsCode,
                Message = chequeIssueResponse.Message,
            };
        }
    }
}
