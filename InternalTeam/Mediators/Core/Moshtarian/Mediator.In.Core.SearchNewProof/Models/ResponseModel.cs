using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchNewProof.Models
{
    [XmlRoot(ElementName = "com.fanap.business.newproof.valueObjects.SearchEsbNewProofImages")]
    public class SearchEsbNewProofImage
    {
        [XmlElement(ElementName = "newProofNumber")]
        public string NewProofNumber { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "base64ImageList")]
        public Base64ImageList Base64ImageList { get; set; }
    }

    [XmlRoot(ElementName = "base64ImageList")]
    public class Base64ImageList
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "searchEsbNewProofImages")]
    public class SearchEsbNewProofImages
    {
        [XmlElement(ElementName = "com.fanap.business.newproof.valueObjects.SearchEsbNewProofImages")]
        public List<SearchEsbNewProofImage> SearchEsbNewProofImagesList { get; set; }
        
        [XmlElement(ElementName = "ir.dotin.newproof.dto.SearchEsbNewProofImages")]
        public List<SearchEsbNewProofImagesDotin> searchEsbNewProofImagesDotin { get; set; }
    }

    [XmlRoot(ElementName = "searchEsbNewProofVO")]
    public class SearchEsbNewProofVO
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "birthCertificateNumber")]
        public string BirthCertificateNumber { get; set; }
        [XmlElement(ElementName = "birthCertificateSeriaNumber")]
        public string BirthCertificateSeriaNumber { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "cellPhoneNumber")]
        public string CellPhoneNumber { get; set; }
        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "fax")]
        public string? Fax { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "city")]
        public string City { get; set; }
        [XmlElement(ElementName = "mainStreet")]
        public string MainStreet { get; set; }
        [XmlElement(ElementName = "alley")]
        public string Alley { get; set; }
        [XmlElement(ElementName = "plaque")]
        public string Plaque { get; set; }
        [XmlElement(ElementName = "floor")]
        public string? Floor { get; set; }
        [XmlElement(ElementName = "unit")]
        public string? Unit { get; set; }
        [XmlElement(ElementName = "telex")]
        public string? Telex { get; set; }
        [XmlElement(ElementName = "searchEsbNewProofImages")]
        public SearchEsbNewProofImages SearchEsbNewProofImages { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.newproof.valueObjects.SearchEsbNewProofResultVO")]
    public class SearchEsbNewProofResultFanap
    {
        [XmlElement(ElementName = "searchEsbNewProofVO")]
        public SearchEsbNewProofVO SearchEsbNewProofVO { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "ir.dotin.newproof.dto.SearchEsbNewProofImages")]
    public class SearchEsbNewProofImagesDotin

    {
        [XmlElement(ElementName = "newProofNumber")]
        public string NewProofNumber { get; set; }
        [XmlElement(ElementName = "base64ImageList")]
        public Base64ImageList Base64ImageList { get; set; }
    }

    [XmlRoot(ElementName = "ir.dotin.newproof.dto.SearchEsbNewProofResultVO")]
    public class SearchEsbNewProofResultDotin
    {
        [XmlElement(ElementName = "searchEsbNewProofVO")]
        public SearchEsbNewProofVO SearchEsbNewProofVO { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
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

