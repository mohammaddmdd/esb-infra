using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Mediator.Test.ExternalActiveMqSwitch.Transfer
{
    public class RequestModel
    {
        public int SeqCounter { get; set; } = 9080;
        private string _transactionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo);

        public string Code { get; set; } = "1005";
        public string IP { get; set; } = "127.0.0.1";
        public string Email { get; set; } = "a@a.ocm";
        public string AppName { get; set; }
        public int OrigTerminalType { get; set; } = 59;
        public string CardNumber { get; set; } = "5022291000011112";
        public long MerchantCode { get; set; } = 253;
        public int TerminalCode { get; set; } = 175;
        public long ReferenceNumber { get; set; } = 1223220;
        public int TerminalType { get; set; } = 59;
        public int Cvv2 { get; set; } = 596;
        public int Pin2 { get; set; } = 159357;
        public string ExpireYear { get; set; } = "15";
        public string ExpireMonth { get; set; } = "01";
        public string DestinationCardNum { get; set; } = "5022291011112222";
        public long PayAmount { get; set; } = 100;
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }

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
            result.Append("<seqCounter>" + SeqCounter + "</seqCounter>");
            result.Append("<merchantCode>" + MerchantCode + "</merchantCode>");
            result.Append("<terminalCode>" + TerminalCode + "</terminalCode>");
            result.Append("<transactionDate>" + _transactionDate + "</transactionDate>");
            result.Append("<pin2>" + Pin2 + "</pin2>");
            result.Append("<cvv2>" + Cvv2 + "</cvv2>");
            result.Append("<expireYear>" + ExpireYear + "</expireYear>");
            result.Append("<expireMonth>" + ExpireMonth + "</expireMonth>");
            result.Append("<IP>" + IP + "</IP>");
            result.Append("<eMail>" + Email + "</eMail>");
            result.Append("<terminalType>" + TerminalType + "</terminalType>");
            result.Append("<origTerminalType>" + OrigTerminalType + "</origTerminalType>");
            result.Append("<destinationCardNum>" + DestinationCardNum + "</destinationCardNum>");
            result.Append("<payAmount>" + PayAmount + "</payAmount>");

            result.Append(extraFields);

            result.Append("</command>");
            string xml = RefineXML(result.ToString());
            return xml;
        }

        protected string RefineXML(string xml)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);
            //var node = xmlDoc.GetElementsByTagName("cvv2")[0];
            //if (node != null)
            //    node.ParentNode.RemoveChild(node);
            //node = xmlDoc.GetElementsByTagName("expireYear")[0];
            //if (node != null)
            //    node.ParentNode.RemoveChild(node);
            //node = xmlDoc.GetElementsByTagName("expireMonth")[0];
            //if (node != null)
            //    node.ParentNode.RemoveChild(node);
            return xmlDoc.InnerXml;
        }
    }
}
