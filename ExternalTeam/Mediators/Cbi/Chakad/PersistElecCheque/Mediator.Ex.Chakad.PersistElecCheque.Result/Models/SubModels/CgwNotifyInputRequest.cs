
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Result.Models.SubModels
{
    public class CgwNotifyInputRequest
    {
        public string NationalCode { get; set; }

        public string SayadNumber { get; set; }

        public string Message { get; set; }

        public int? RsCode {  get; set; }

        public Dictionary<string, string> RequestHeaders { get; set; }

        public static CgwNotifyInputRequest Create(string nationalCode, string sayadNumber, ChequeIssueResponse chequeIssueResponse)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) || string.IsNullOrWhiteSpace(sayadNumber))
                return null;

            return new CgwNotifyInputRequest
            {
                NationalCode = nationalCode,
                SayadNumber = sayadNumber,
                RsCode = chequeIssueResponse.RsCode,
                Message = chequeIssueResponse.Message
            };
        }
    }
}
