using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels
{
    [XmlRoot(ElementName = "Cheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class ChequeResponseTest
    {
        [XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public decimal? Amount { get; set; }

        [XmlElement(ElementName = "BankCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public long? BankCode { get; set; }

        [XmlElement(ElementName = "BouncedAmount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public decimal? BouncedAmount { get; set; }

        [XmlElement(ElementName = "BouncedDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BouncedDate { get; set; }

        [XmlElement(ElementName = "BouncedReason", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public BouncedReasonTestResponse BouncedReason { get; set; }

        [XmlElement(ElementName = "BranchBounced", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]

        public string BranchBounced { get; set; }

        

        [XmlElement(ElementName = "BranchOrigin", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BranchOrigin { get; set; }

        [XmlElement(ElementName = "ChannelKind", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public long? ChannelKind { get; set; }

        [XmlElement(ElementName = "CurrencyCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string CurrencyCode { get; set; }

        [XmlElement(ElementName = "CurrencyRate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public float? CurrencyRate { get; set; }

        [XmlElement(ElementName = "DeadlineDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string DeadlineDate { get; set; }

        [XmlElement(ElementName = "IBAN", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string IBAN { get; set; }

        [XmlElement(ElementName = "Serial", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string Serial { get; set; }

        [XmlElement(ElementName = "LetterDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string LetterDate { get; set; }

        [XmlElement(ElementName = "LetterNumber", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string LetterNumber { get; set; }

        [XmlElement(ElementName = "BouncedBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BouncedBranchName { get; set; }

        [XmlElement(ElementName = "IdCheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public long? IdCheque { get; set; }

        [XmlElement(ElementName = "OriginBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string OriginBranchName { get; set; }
    }

    public class ChequeResultTest
    {
        public decimal? Amount { get; set; }
        public long? BankCode { get; set; }
        public decimal? BouncedAmount { get; set; }
        public string BouncedBranchName { get; set; }
        public string BouncedDate { get; set; }
        public List<long?> BouncedReason { get; set; }
        public string BranchBounced { get; set; }

        public string BranchOrigin { get; set; }

        public long? ChannelKind { get; set; }

        public string CurrencyCode { get; set; }

        public float? CurrencyRate { get; set; }

        public string DeadlineDate { get; set; }

        public string IBAN { get; set; }

        public string Serial { get; set; }

        public string LetterDate { get; set; }

        public string LetterNumber { get; set; }

        public long? IdCheque { get; set; }

        public string OriginBranchName { get; set; }

        public static ChequeResultTest Create(GetMinimumChequeInfoByIdChequeResultTest response)
        {
            if (response is null || response.Cheque is null)
                return null;
            return new ChequeResultTest
            {
                Amount = response.Cheque.Amount,
                BankCode = response.Cheque.BankCode,
                BouncedAmount = response.Cheque.BouncedAmount,
                BouncedBranchName = response.Cheque.BouncedBranchName,
                BouncedDate = response.Cheque.BouncedDate,
                BouncedReason = response.Cheque.BouncedReason?.Int,
                BranchBounced = response.Cheque.BranchBounced,
                BranchOrigin = response.Cheque.BranchOrigin,
                ChannelKind = response.Cheque.ChannelKind,
                CurrencyCode = response.Cheque.CurrencyCode,
                CurrencyRate = response.Cheque.CurrencyRate,
                DeadlineDate = response.Cheque.DeadlineDate,
                IBAN = response.Cheque.IBAN,
                IdCheque = response.Cheque.IdCheque,
                LetterDate = response.Cheque.LetterDate,
                LetterNumber = response.Cheque.LetterNumber,
                OriginBranchName = response.Cheque.OriginBranchName,
                Serial = response.Cheque.Serial
            };
        }
    }
}
