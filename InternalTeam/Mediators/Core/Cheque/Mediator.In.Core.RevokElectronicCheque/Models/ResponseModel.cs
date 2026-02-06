using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.RevokElectronicCheque.Models
{
    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
        public string GetValue(string key)
        {
            return Entry.FirstOrDefault(e => e.String.Count == 2 && e.String?.FirstOrDefault()?.ToLower() == key.ToLower())?.String?.LastOrDefault() ?? string.Empty;
        }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.GeneralVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
