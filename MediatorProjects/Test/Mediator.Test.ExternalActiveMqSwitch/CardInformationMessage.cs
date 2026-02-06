using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Mediator.Test.ExternalActiveMqSwitch
{
    public class CardInformationMessage
    {
        private int _seqCounter = 9080;
        private string _transactionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo);

        public string Code { get; set; } = "1006";
        public string DestinationCardNum { get; set; } = "5022291011112222";
        public string Languange { get; set; } = "Fa";
        public string IP { get; set; } = "127.0.0.1";
        public string Email { get; set; } = "a@a.ocm";
        public int ModernTerminalType { get; set; } = 59;
        public string AppName { get; set; }
        public string CardHolderMobileNo { get; set; }
        public string CardNumber { get; set; } = "5022291012341234";
        public long MerchantCode { get; set; } = 253;
        public int TerminalCode { get; set; } = 175;
        public long ReferenceNumber { get; set; } = 1223220;
        public int TerminalType { get; set; } = 59;

        public string ToXML()
        {
            StringBuilder result = new StringBuilder();
            result.Append("<cardNumber>" + CardNumber + "</cardNumber>");
            result.Append("<destinationCardNum>" + DestinationCardNum + "</destinationCardNum>");
            result.Append("<language>" + Languange + "</language>");

            return ToXMLBase(result.ToString());
        }

        public string ToXMLBase(string extraFields = "")
        {
            StringBuilder result = new StringBuilder();
            result.Append("<?xml version=\"1.0\"?>");
            result.Append("<command>");
            result.Append("<commandID>" + Code + "</commandID>");
            result.Append("<referenceNumber>" + ReferenceNumber + "</referenceNumber>");
            result.Append("<seqCounter>" + _seqCounter + "</seqCounter>");
            result.Append("<merchantCode>" + MerchantCode + "</merchantCode>");
            result.Append("<terminalCode>" + TerminalCode + "</terminalCode>");
            result.Append("<transactionDate>" + _transactionDate + "</transactionDate>");
            result.Append("<IP>" + IP + "</IP>");
            result.Append("<eMail>" + Email + "</eMail>");
            result.Append("<terminalType>" + TerminalType + "</terminalType>");
            result.Append("<origTerminalType>" + ModernTerminalType + "</origTerminalType>");

            if (string.IsNullOrWhiteSpace(CardHolderMobileNo))
                result.Append("<cardHolderMobileNo></cardHolderMobileNo>");
            else
                result.Append("<cardHolderMobileNo>" + CardHolderMobileNo + "</cardHolderMobileNo>");

            result.Append(extraFields);

            result.Append("</command>");
            string xml = RefineXML(result.ToString());
            return xml;
        }

        protected string RefineXML(string xml)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);
            var node = xmlDoc.GetElementsByTagName("cvv2")[0];
            if (node != null)
                node.ParentNode.RemoveChild(node);
            node = xmlDoc.GetElementsByTagName("expireYear")[0];
            if (node != null)
                node.ParentNode.RemoveChild(node);
            node = xmlDoc.GetElementsByTagName("expireMonth")[0];
            if (node != null)
                node.ParentNode.RemoveChild(node);
            return xmlDoc.InnerXml;
        }
    }
}
