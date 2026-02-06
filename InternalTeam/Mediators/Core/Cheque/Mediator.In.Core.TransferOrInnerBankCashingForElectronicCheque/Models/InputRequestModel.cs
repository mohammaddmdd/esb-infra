using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public void ChequeTypeConvertToPhrase()
        {
            switch (ChequeType)
            {
                case "1":
                    ChequeType = "Common_Cheque";
                    break;
                case "2":
                    ChequeType = "Issuable_Cheque";
                    break;
                case "3":
                    ChequeType = "Certified_Cheque";
                    break;
                default:
                    break;
            }
        }

        public void ChequeTypeConvertToNumber()
        {
            switch (ChequeType)
            {
                case "Common_Cheque":
                    ChequeType = "1";
                    break;
                case "Issuable_Cheque":
                    ChequeType = "2";
                    break;
                case "Certified_Cheque":
                    ChequeType = "3";
                    break;
                default:
                    break;
            }
        }

        public void ChequeMediaConvertToPhrase()
        {
            switch (ChequeMedia)
            {
                case "1":
                    ChequeMedia = "CHEQUE_MEDIA_PAPER";
                    break;
                case "2":
                    ChequeMedia = "CHEQUE_MEDIA_DIGITAL";
                    break;
                default:
                    break;
            }
        }

        public void ChequeMediaConvertToNumber()
        {
            switch (ChequeMedia)
            {
                case "CHEQUE_MEDIA_PAPER":
                    ChequeMedia = "1";
                    break;
                case "CHEQUE_MEDIA_DIGITAL":
                    ChequeMedia = "2";
                    break;
                default:
                    break;
            }
        }


        public string SerialNo { get; set; }
        public string FromIban { get; set; }
        public List<string> HolderShahabId { get; set; }
        public List<string> HolderIdCode { get; set; }
        public List<int> HolderIdentifierType { get; set; }
        public int? BounceCheque { get; set; }
        public string CarrierShahabId { get; set; }
        public int? CarrierIdentifierType { get; set; }
        public string SayadId { get; set; }
        public string ChequeNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ChequeDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ChequeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ChequeMedia { get; set; }

        public string AcquireIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string AcquireDepositNumber { get; set; }
        public string AcquireTransferMoney { get; set; }
        public string CarrierNationalCode { get; set; }
        public string CarrierNationality { get; set; }
        public string CarrierLastName { get; set; }
        public string CarrierName { get; set; }
        public string RearImage { get; set; }
        public string FrontImage { get; set; }
        public string AcquireBranchCode { get; set; }
        public List<Acquire> Acquires { get; set; }
        public bool CanBouncedCheque { get; set; }
        public bool IsChequeSigned { get; set; }
    }

    public class Acquire
    {
        public bool RealCustomer { get; set; }
        public string Name { get; set; }
        public string NationalityCode { get; set; }
        public string NationalCode { get; set; }
        public string ShahabCode { get; set; }
    }
}