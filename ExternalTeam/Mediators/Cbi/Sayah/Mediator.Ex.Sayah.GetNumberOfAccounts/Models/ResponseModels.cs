using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Mediator.Ex.Sayah.GetNumberOfAccounts.Models
{
    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class ReturnValue
    {
        [XmlElement(ElementName = "EnferadiGheireTejari", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string EnferadiGheireTejari { get; set; }

        [XmlElement(ElementName = "EnferadiGheireTejari_NotLabled", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string EnferadiGheireTejari_NotLabled { get; set; }

        [XmlElement(ElementName = "EnferadiGheireTejari_Raked", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string EnferadiGheireTejari_Raked { get; set; }

        [XmlElement(ElementName = "MoshtarakGheireTejari", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string MoshtarakGheireTejari { get; set; }

        [XmlElement(ElementName = "MoshtarakGheireTejari_NotLabled", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string MoshtarakGheireTejari_NotLabled { get; set; }

        [XmlElement(ElementName = "MoshtarakGheireTejari_Raked", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string MoshtarakGheireTejari_Raked { get; set; }
    }

    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class Error
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorCd { get; set; }

        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorDsc { get; set; }
    }

    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public List<Error> Error { get; set; }
    }

    [XmlRoot(ElementName = "GetNumberOfAccountsResult", Namespace = "http://tempuri.org/")]
    public class GetNumberOfAccountsResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public Errors Errors { get; set; }

        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool HasError { get; set; }

        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public ReturnValue ReturnValue { get; set; }
      
    }

    [XmlRoot(ElementName = "GetNumberOfAccountsResponse", Namespace = "http://tempuri.org/")]
    public class GetNumberOfAccountsResponse
    {
        [XmlElement(ElementName = "GetNumberOfAccountsResult", Namespace = "http://tempuri.org/")]
        public GetNumberOfAccountsResult GetNumberOfAccountsResult { get; set; }

    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetNumberOfAccountsResponse", Namespace = "http://tempuri.org/")]
        public GetNumberOfAccountsResponse GetNumberOfAccountsResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }

}