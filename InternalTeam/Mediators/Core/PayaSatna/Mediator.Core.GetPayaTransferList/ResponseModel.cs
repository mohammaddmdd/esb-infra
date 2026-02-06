using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.GetPayaTransferList
{
    [XmlRoot(ElementName = "com.fanap.ach.classes.OrderPack")]
    public class OrderPack
    {
        [XmlElement(ElementName = "endNew")]
        public string EndNew { get; set; }

        [XmlElement(ElementName = "execDate")]
        public string ExecDate { get; set; }

        [XmlElement(ElementName = "amount")]
        public long Amount { get; set; }

        [XmlElement(ElementName = "bank")]
        public string Bank { get; set; }

        [XmlElement(ElementName = "state")]
        public string State { get; set; }

        [XmlElement(ElementName = "datetime")]
        public string Datetime { get; set; }

        [XmlElement(ElementName = "branchId")]
        public int BranchId { get; set; }

        [XmlElement(ElementName = "sheb")]
        public string SrcIban { get; set; }

        [XmlElement(ElementName = "acc")]
        public string SrcDepositNumber { get; set; }

        [XmlElement(ElementName = "accsheb")]
        public string Sheb { get; set; }
        
        [XmlElement(ElementName = "srcComment")]
        public string SrcComment { get; set; }
       
        [XmlElement(ElementName = "accname")]
        public string Accname { get; set; }

        [XmlElement(ElementName = "newFormatState")]
        public string NewFormatState { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.ach.classes.OrderPack")]
        public List<OrderPack> OrderPack { get; set; } = new List<OrderPack>();
    }
}
