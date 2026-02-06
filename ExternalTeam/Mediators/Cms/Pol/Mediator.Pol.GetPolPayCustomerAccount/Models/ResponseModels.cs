using System.Xml.Serialization;

namespace Mediator.Pol.GetPolPayCustomerAccount.Models
{
    [XmlRoot("com.fanap.polPay.customer.dto.CustomerAccountResponseDTOs")]
    public class Response
    {
        [XmlElement("rsCode")]
        public string RsCode { get; set; }

        [XmlElement("inputData")]
        public string InputData { get; set; }

        [XmlElement("message")]
        public string Message { get; set; }

        [XmlElement("coreRSCode")]
        public string CoreRsCode { get; set; }

        [XmlArray("customerAccountResponseList")]
        [XmlArrayItem("com.fanap.polPay.customer.dto.CustomerDTO", typeof(CustomerDTO))]
        public List<CustomerDTO> CustomerAccountResponseList { get; set; }
    }


    [XmlRoot("com.fanap.polPay.customer.dto.CustomerDTO")]
    public class CustomerDTO
    {
        [XmlElement("firstName")]
        public string FirstName { get; set; }

        [XmlElement("lastName")]
        public string LastName { get; set; }

        [XmlElement("nationalCode")]
        public string NationalCode { get; set; }

        [XmlElement("cellPhoneNumber")]
        public string CellPhoneNumber { get; set; }

        [XmlElement("messageIdentifier")]
        public string MessageIdentifier { get; set; }

        [XmlElement("customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement("ibanNumber")]
        public string IbanNumber { get; set; }

        [XmlElement("state")]
        public string State { get; set; }

        [XmlElement("branchCode")]
        public string BranchCode { get; set; }

        [XmlElement("branchName")]
        public string BranchName { get; set; }

        [XmlElement("terminal")]
        public string Terminal { get; set; }

        [XmlElement("providerType")]
        public string ProviderType { get; set; }

        [XmlElement("registrationDate")]
        public string RegistrationDate { get; set; }

        [XmlElement("terminalTypeTitle")]
        public string TerminalTypeTitle { get; set; }

        [XmlElement("updateDate")]
        public string UpdateDate { get; set; }

        [XmlElement("ibanState")]
        public string IbanState { get; set; }
    }


}
