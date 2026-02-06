using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.SepahWebServiceGate.GetCustomerCardListRequest
{
    [XmlRoot]
    public class Result
    {
        [XmlElement("com.fanap.cms.service.valueobjects.CardListVO")]
        public CardListVO GeneralVo { get; set; }

        //[XmlElement("com.fanap.cms.service.valueobjects.CardVO")]

    }

    [XmlType("com.fanap.cms.service.valueobjects.CardListVO")]
    public class CardListVO
    {
        public string rsCode { get; set; }
        public string message { get; set; }
        public string inputData { get; set; }
        public string coreRSCode { get; set; }
        public List<CardVO> cards { get; set; }
    }

    [XmlType("com.fanap.cms.service.valueobjects.CardVO")]
    public class CardVO
    {
        public string cardPAN { get; set; }
        public string state { get; set; }
        public string cvv2 { get; set; }
        public string expireDate { get; set; }
        public string mainDepositNumber { get; set; }
        public string subsidiaryAccountNumbers { get; set; }
        public string accountType { get; set; }
        public string hasPin3 { get; set; }
        public string pin2State { get; set; }
        public string pin1ValidationType { get; set; }
        public string pin2ValidationType { get; set; }
        public string supportQRCode { get; set; }
        public string readyToDeliver { get; set; }
    }

}
