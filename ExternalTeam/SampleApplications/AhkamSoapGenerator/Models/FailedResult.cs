using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace AhkamSoapGenerator.Models
{

    public class FailedResult
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        public static string CreateSOAP()
        {
            var doc = new XmlDocument();
            var root = doc.CreateElement("soap12", "Envelope", "http://www.w3.org/2003/05/soap-envelope");
            root.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            root.SetAttribute("xmlns:xsd", "http://www.w3.org/2001/XMLSchema");
            doc.AppendChild(root);
            var body = root.AppendChild(doc.CreateElement("soap12", "Body", "http://www.w3.org/2003/05/soap-envelope"));
            var failed = doc.CreateElement("FailedJudicalOrderResponse");
            failed.SetAttribute("xmlns", "http://tempuri.org/");
            var failedJudicalOrderResponse = body.AppendChild(failed);
            var failedJudicalOrderResult = failedJudicalOrderResponse.AppendChild(doc.CreateElement("FailedJudicalOrderResult"));
            failedJudicalOrderResult.AppendChild(doc.CreateElement("ErrorCode")).InnerText = "error";
            failedJudicalOrderResult.AppendChild(doc.CreateElement("ErrorMessage")).InnerText = "errorDesc";
            return doc.InnerXml;
        }
    }   
}