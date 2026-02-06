using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Pichak.IssueCheque.Models
{
    public class OutputRequest
    {
        [JsonProperty("accountOwners")]
        public List<OutputBeneficiary> AccountOwners { get; set; }

        [JsonProperty("receivers")]
        public List<OutputBeneficiary> Receivers { get; set; }

        [JsonProperty("signers")]
        public List<OutputSigners> Signers { get; set; }

        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }

        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }

        [JsonProperty("fromIban")]
        public string FromIban { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("toIban")]
        public string ToIban { get; set; }

        [JsonProperty("currency")]
        public int Currency { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("chequeType")]
        public int ChequeType { get; set; }

        [JsonProperty("chequeMedia")]
        public int ChequeMedia { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        internal static OutputRequest Create(InputRequest inputPureRequest)
        {
            var receivers = new List<OutputBeneficiary>();
            var signers = new List<OutputSigners>();
            var accountOwners = new List<OutputBeneficiary>();

            foreach (var accountOwner in inputPureRequest.AccountOwners)
            {
                accountOwners.Add(new OutputBeneficiary
                {
                    IdCode = accountOwner.IdCode,
                    IdType = accountOwner.IdType,
                    Name = accountOwner.Name,
                    ShahabId = accountOwner.ShahabId
                });
            }

            foreach (var receiver in inputPureRequest.Receivers)
            {
                receivers.Add(new OutputBeneficiary
                {
                    IdCode = receiver.IdCode,
                    IdType = receiver.IdType,
                    Name = receiver.Name,
                    ShahabId = receiver.ShahabId
                });
            }

            foreach (var signer in inputPureRequest.Signers)
            {
                signers.Add(new OutputSigners
                {
                    LegalStamp = signer.LegalStamp,
                    Signer = new OutputBeneficiary
                    {
                        IdCode = signer.Signer.IdCode,
                        IdType = signer.Signer.IdType,
                        Name = signer.Signer.Name,
                        ShahabId = signer.Signer.ShahabId
                    },
                    SignGrantor = signer.SignGrantor != null 
                    ? new OutputBeneficiary
                    {
                        IdCode = signer.SignGrantor.IdCode,
                        IdType = signer.SignGrantor.IdType,
                        Name = signer.SignGrantor.Name,
                        ShahabId = signer.SignGrantor.ShahabId
                    } 
                    : null
                });
            }

            return new OutputRequest
            {
                Signers = signers,
                Receivers = receivers,
                AccountOwners = accountOwners,
                Amount = inputPureRequest.Amount,
                Reason = inputPureRequest.Reason,
                ToIban = inputPureRequest.ToIban,
                SayadId = inputPureRequest.SayadId,
                DueDate = inputPureRequest.DueDate,
                BankCode = inputPureRequest.BankCode,
                FromIban = inputPureRequest.FromIban,
                Currency = inputPureRequest.Currency,
                SerialNo = inputPureRequest.SerialNo,
                SeriesNo = inputPureRequest.SeriesNo,
                ChequeType = inputPureRequest.ChequeType,
                BranchCode = inputPureRequest.BranchCode,
                ChequeMedia = inputPureRequest.ChequeMedia,
                Description = inputPureRequest.Description,
            };
        }
    }


    public class OutputBeneficiary
    {
        [JsonProperty(propertyName: "name")]
        public string Name { get; set; }

        [JsonProperty(propertyName: "shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty(propertyName: "idCode")]
        public string IdCode { get; set; }

        [JsonProperty(propertyName: "idType")]
        public int IdType { get; set; }
    }

    public class OutputSigners
    {
        [JsonProperty(propertyName: "signer")]
        public OutputBeneficiary Signer { get; set; }

        [JsonProperty(propertyName: "signGrantor")]
        public OutputBeneficiary SignGrantor { get; set; }

        [JsonProperty(propertyName: "legalStamp")]
        public int LegalStamp { get; set; }
    }
}
