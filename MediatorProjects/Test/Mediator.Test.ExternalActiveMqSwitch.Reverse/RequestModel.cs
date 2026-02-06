using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Mediator.Test.ExternalActiveMqSwitch.Reverse
{
    public class RequestModel
    {
        public RequestModel()
        {

        }

        public RequestModel(string transactionDate)
        {
            OriginalTransactionDate = transactionDate;
        }

        private int _seqCounter = 9081;
        private string _transactionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo);

        public string Code { get; set; } = "2005";
        public string AppName { get; set; }
        public int OrigTerminalType { get; set; } = 59;
        public string CardNumber { get; set; } = "5022291000011112";
        public long MerchantCode { get; set; } = 253;
        public int TerminalCode { get; set; } = 175;
        public long ReferenceNumber { get; set; } = 1223217;
        public int TerminalType { get; set; } = 59;
        public string OriginalTransactionDate { get; set; }
        public int OriginalReferenceNumber { get; set; } = 1223220;
        public int OriginalSeqCounter { get; set; } = 9080;

        public string ToXML()
        {
            StringBuilder result = new StringBuilder();
            result.Append("<cardNumber>" + CardNumber + "</cardNumber>");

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
            result.Append("<terminalType>" + TerminalType + "</terminalType>");
            result.Append("<origTerminalType>" + OrigTerminalType + "</origTerminalType>");
            result.Append("<originalTransactionDate>" + OriginalTransactionDate + "</originalTransactionDate>");
            result.Append("<originalReferenceNumber>" + OriginalReferenceNumber + "</originalReferenceNumber>");
            result.Append("<originalSeqCounter>" + OriginalSeqCounter + "</originalSeqCounter>");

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
