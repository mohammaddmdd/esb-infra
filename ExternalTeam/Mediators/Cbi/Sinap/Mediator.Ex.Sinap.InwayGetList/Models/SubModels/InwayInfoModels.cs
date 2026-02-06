using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.Ex.Sinap.InwayGetList.Models.SubModels
{
    [XmlRoot(ElementName = "InwayInfo", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
    public class InwayInfoResponse
    {
        [XmlElement(ElementName = "DestinationBranch", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string DestinationBranch { get; set; }
        [XmlElement(ElementName = "InwayItemList", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public InwayItemList InwayItemList { get; set; }
        [XmlElement(ElementName = "ReceivingDate", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string ReceivingDate { get; set; }
        [XmlElement(ElementName = "SendingDate", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string SendingDate { get; set; }
        [XmlElement(ElementName = "SourceBranch", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string SourceBranch { get; set; }
        [XmlElement(ElementName = "TrackingCode", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string TrackingCode { get; set; }
        [XmlElement(ElementName = "TransporterFName", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string TransporterFName { get; set; }
        [XmlElement(ElementName = "TransporterLName", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string TransporterLName { get; set; }
        [XmlElement(ElementName = "TransporterNationalCode", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public string TransporterNationalCode { get; set; }
        [XmlElement(ElementName = "BankNoteTahdast", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public long? BankNoteTahdast { get; set; }
        [XmlElement(ElementName = "CoinTahdast", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
        public long? CoinTahdast { get; set; }
    }

    public class InwayInfoResult
    {
        public string DestinationBranch { get; set; }
        public List<InwayItemResult> InwayItemList { get; set; }
        public string ReceivingDate { get; set; }
        public string SendingDate { get; set; }
        public string SourceBranch { get; set; }
        public string TrackingCode { get; set; }
        public string TransporterFName { get; set; }
        public string TransporterLName { get; set; }
        public string TransporterNationalCode { get; set; }
        public long? BankNoteTahdast { get; set; }
        public long? CoinTahdast { get; set; }

        public static InwayInfoResult Set(InwayInfoResponse response)
        {
            if (response is null) return null;

            return new InwayInfoResult
            {
                DestinationBranch = response.DestinationBranch,
                InwayItemList = response.InwayItemList?.InwayItem != null && response.InwayItemList.InwayItem.Any() ? response.InwayItemList.InwayItem.Select(InwayItemResult.Set).ToList() : null,
                ReceivingDate = response.ReceivingDate,
                SendingDate = response.SendingDate,
                SourceBranch = response.SourceBranch,
                TrackingCode = response.TrackingCode,
                TransporterFName = response.TransporterFName,
                TransporterLName = response.TransporterLName,
                TransporterNationalCode = response.TransporterNationalCode,
                BankNoteTahdast = response.BankNoteTahdast,
                CoinTahdast = response.CoinTahdast
            };
        }
    }
}
