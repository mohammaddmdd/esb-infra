using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pichak.IssueChequeStart
{
    public class RequestModel
    {
        [JsonConverter(typeof(ValidateLengthRange), 0, 1, false)]
        public int ChequeType { get; set; } = 1;
        [JsonConverter(typeof(ValidateLengthRange), 0, 1, false)]
        public int ChequeMedia { get; set; } = 1;
        public IList<Item> AccountOwners { get; set; }
        public IList<SignerItem> Signers { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 0, 3, true)]
        public string BankCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string IdentificationNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public IList<Item> Receivers { get; set; }

        public IList<string> IdentificationNumbersigners { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 0, 16, true)]
        public string SayadId { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 0, 20, true)]
        public string SerialNo { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 0, 10, true)]
        public string SeriesNo { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 0, 16, true)]
        public long Amount { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 8, true)]
        public string DueDate { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 0, 250, true)]
        public string Description { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 26)]
        public string ToIban { get; set; }
        [JsonConverter(typeof(ValidateLengthRange), 26)]
        public string FromIban { get; set; }

        public string Reason { get; set; }

        public bool IsBadRequest()
        {


            if ((ChequeType == 2 && (AccountOwners == null ||
                !AccountOwners.Any() ||
                Signers == null ||
                !Signers.Any())) ||
                ((AccountOwners != null && AccountOwners.Any(x => x == null)) || AccountOwners != null && AccountOwners.Any() && (AccountOwners.Any(x => !new[] { 1, 2, 3, 4 }.Contains(x.IdType) || string.IsNullOrEmpty(x.ShahabId) || x.ShahabId.Length != 16 || (x.IdType == 1 && x.IdCode.Length != 10) || (x.IdType == 2 && x.IdCode.Length != 11) || ((x.IdType == 3 || x.IdType == 4) && x.IdCode.Length > 16)))) ||
                ((Signers != null && Signers.Any(x => x == null)) || Signers != null && Signers.Any() && (Signers.Any(x => !new[] { 1, 3 }.Contains(x.Signer.IdType) || string.IsNullOrEmpty(x.Signer.ShahabId) || x.Signer.ShahabId.Length != 16 || (x.Signer.IdType == 1 && x.Signer.IdCode.Length != 10) || (x.Signer.IdType == 3 && x.Signer.IdCode.Length > 16)) ||
                (Signers.Any(x => x.SignGrantor != null) &&
                 Signers.Any(x => !new[] { 1, 2, 3, 4 }.Contains(x.SignGrantor.IdType) || string.IsNullOrEmpty(x.SignGrantor.ShahabId) || x.SignGrantor.ShahabId.Length != 16 || (x.SignGrantor.IdType == 1 && x.SignGrantor.IdCode.Length != 10) || (x.SignGrantor.IdType == 2 && x.SignGrantor.IdCode.Length != 11) || ((x.SignGrantor.IdType == 3 || x.SignGrantor.IdType == 4) && x.SignGrantor.IdCode.Length > 16))))) ||
                !Receivers.Any() || Receivers.Any(x => x == null) ||
                 Receivers.Any(x => !new[] { 1, 2, 3, 4 }.Contains(x.IdType) || (!string.IsNullOrEmpty(x.ShahabId) && x.ShahabId.Length != 16) || (x.IdType == 1 && x.IdCode.Length != 10) || (x.IdType == 2 && x.IdCode.Length != 11) || ((x.IdType == 3 || x.IdType == 4) && x.IdCode.Length > 16)) ||
                 !DueDate.IsPersianDateValid() ||
                 ((IdentificationNumbersigners == null || !IdentificationNumbersigners.Any() || IdentificationNumbersigners.Any(x => x == null) || IdentificationNumbersigners.Any(string.IsNullOrEmpty)) && (Signers == null || !Signers.Any())) ||
                 (string.IsNullOrEmpty(IdentificationNumber) && (AccountOwners == null || !AccountOwners.Any())))
                return true;

            return false;
        }
    }

    public class SignerItem
    {
        [JsonProperty(Required = Required.Always)]
        public Item Signer { get; set; }
        public Item SignGrantor { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ValidateLengthRange), 1, true)]
        public int LegalStamp { get; set; }
    }


    public class Item
    {
        [JsonConverter(typeof(ValidateLengthRange), 0, 250, true)]
        public string Name { get; set; }

        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string IdCode { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 1, true)]
        public int IdType { get; set; }
    }

    public class SearchChequeRequest
    {
        public int IssuerBankId { get; set; }
        public int FirstResult { get; set; }
        public int MaxResult { get; set; }
        public string SayadSerialNumber { get; set; }
        public int ChequeType { get; set; }


        public static SearchChequeRequest Set(RequestModel model)
        {
            if (model == null)
                return null;
            return new SearchChequeRequest
            {
                FirstResult = 0,
                MaxResult = 100,
                IssuerBankId = -1,
                SayadSerialNumber = model.SayadId,
                ChequeType = model.ChequeType
            };
        }
    }
}
