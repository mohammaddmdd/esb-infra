using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputCheque
    {
        [JsonProperty("accountOwners")]
        public List<OutputAccountOwner> AccountOwners { get; set; }

        [JsonProperty("receivers")]
        public List<OutputReceiver> Receivers { get; set; }

        [JsonProperty("signers")]
        public List<OutputChequeSigner> Signers { get; set; }

        [JsonProperty("guarantors")]
        public List<OutputGuarantor> Guarantors { get; set; }

        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }

        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }

        [JsonProperty("fromIban")]
        public string FromIban { get; set; }

        //chek shavad
        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("toIban")]
        public string ToIban { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("chequeType")]
        public int ChequeType { get; set; }

        [JsonProperty("chequeMedia")]
        public int ChequeMedia { get; set; }

        [JsonProperty("currency")]
        public int Currency { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        internal static OutputCheque Set(InputCheque inputCheque)
        {
            if (inputCheque == null)
                return null;

            return new OutputCheque
            {
                AccountOwners = inputCheque.AccountOwners?.Select(OutputAccountOwner.Set).ToList(),
                Receivers = inputCheque.Receivers?.Select(OutputReceiver.Set).ToList(),
                Signers = inputCheque.Signers?.Select(OutputChequeSigner.Set).ToList(),
                Guarantors = inputCheque.Guarantors?.Select(OutputGuarantor.Set).ToList(),
                SayadId = inputCheque.SayadId,
                SerialNo = inputCheque.SerialNo,
                SeriesNo = inputCheque.SeriesNo,
                FromIban = inputCheque.FromIban,
                Amount = inputCheque.Amount,
                DueDate = inputCheque.DueDate,
                Description = inputCheque.Description,
                ToIban = inputCheque.ToIban,
                BankCode = inputCheque.BankCode,
                BranchCode = inputCheque.BranchCode,
                ChequeType = inputCheque.ChequeType,
                ChequeMedia = inputCheque.ChequeMedia,
                Currency = inputCheque.Currency,
                Reason = inputCheque.Reason
            };
        }
    }
}
