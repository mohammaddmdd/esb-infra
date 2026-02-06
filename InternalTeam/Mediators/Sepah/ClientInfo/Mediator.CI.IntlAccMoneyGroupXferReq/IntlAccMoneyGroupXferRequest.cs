using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CI.IntlAccMoneyGroupXferReq
{
    public class userCredentials
    {
        public string userName { get; set; }
        public string userPassword { get; set; }
    }

    public class clientInfo
    {
        public string gateIndex { get; set; }
        public string gateType { get; set; }
        public string sequence { get; set; }
        public userCredentials userCredentials { get; set; }
    }

    public class destinationTransferInfoList
    {
        public string destinationAccountNumber { get; set; }
        public string destinationAccountType { get; set; }
        public string gateSequence { get; set; }
        public string optionalDescription { get; set; }
        public string specialNumber { get; set; }
        public string transactionAmount { get; set; }
    }

    public class GroupTransferForPresentRequest
    {
        public GroupTransferForPresentRequest(XElement element)
        {
            var xElement = XElement.Parse(XElement.Parse(XElement.Parse(element.LastNode.ToString()).LastNode.ToString()).LastNode.ToString());
            gateIndex = xElement.GetXmlPropValue("gateIndex");
            gateType = xElement.GetXmlPropValue("gateType");
            sourceAccountNumber = xElement.GetXmlPropValue("sourceAccountNumber");
            sourceAccountType = xElement.GetXmlPropValue("sourceAccountType");
            totalAmount = xElement.GetXmlPropValue("totalAmount");
            transactionTime = xElement.GetXmlPropValue("transactionTime");
            transactionDate = xElement.GetXmlPropValue("transactionDate");
            destinationTransferInfoList = xElement.Elements("destinationTransferInfoList").Select(x => new destinationTransferInfoList
            {
                destinationAccountNumber = x.GetXmlPropValue("destinationAccountNumber"),
                destinationAccountType = x.GetXmlPropValue("destinationAccountType"),
                gateSequence = x.GetXmlPropValue("gateSequence"),
                optionalDescription = x.GetXmlPropValue("optionalDescription"),
                specialNumber = x.GetXmlPropValue("specialNumber"),
                transactionAmount = x.GetXmlPropValue("transactionAmount")
            }).ToList();
        }
        public List<destinationTransferInfoList> destinationTransferInfoList { get; set; }
        public string gateIndex { get; set; }
        public string gateType { get; set; }
        public string sourceAccountNumber { get; set; }
        public string sourceAccountType { get; set; }
        public string totalAmount { get; set; }
        public string transactionDate { get; set; }
        public string transactionTime { get; set; }

        public bool IsValid()
        {
            return
                !string.IsNullOrWhiteSpace(sourceAccountNumber) &&
                //!string.IsNullOrWhiteSpace(sourceAccountType) &&
                !string.IsNullOrWhiteSpace(totalAmount) &&
                !string.IsNullOrWhiteSpace(transactionDate) &&
                !string.IsNullOrWhiteSpace(gateIndex) &&
                !string.IsNullOrWhiteSpace(gateType) &&
                destinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.destinationAccountNumber)) &&
                destinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.destinationAccountType)) &&
                destinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.transactionAmount)) &&
                destinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.gateSequence));
        }
    }

    public class groupTransferInternalSepahAccounts
    {
        public clientInfo ClientInfo { get; set; }
        public GroupTransferForPresentRequest GroupTransferForPresentRequest { get; set; }
    }

    public class body
    {
        public groupTransferInternalSepahAccounts GroupTransferInternalSepahAccounts { get; set; }
    }

    public class envelope
    {
        public string header { get; set; }
        public body Body { get; set; }
        public string soapenv { get; set; }
        public string ws { get; set; }
    }
}





