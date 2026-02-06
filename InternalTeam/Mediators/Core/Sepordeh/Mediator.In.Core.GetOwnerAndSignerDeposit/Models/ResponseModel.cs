using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetOwnerAndSignerDeposit.Models
{

    [XmlRoot(ElementName = "type")]
    public class Type
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "state")]
    public class State
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "city")]
    public class City
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.SharedAddress")]
    public class SharedAddress
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "phoneNumber")]
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "type")]
        public Type Type { get; set; }
        [XmlElement(ElementName = "state")]
        public State State { get; set; }
        [XmlElement(ElementName = "city")]
        public City City { get; set; }
        [XmlElement(ElementName = "mainStreet")]
        public string MainStreet { get; set; }
        [XmlElement(ElementName = "alley")]
        public string Alley { get; set; }
        [XmlElement(ElementName = "plaque")]
        public string Plaque { get; set; }
        [XmlElement(ElementName = "floor")]
        public string Floor { get; set; }
        [XmlElement(ElementName = "unit")]
        public string Unit { get; set; }
        [XmlElement(ElementName = "createChannel")]
        public CreateChannel CreateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "updateChannel")]
        public UpdateChannel UpdateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "status")]
        public Status Status { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "fax")]
        public string Fax { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "telex")]
        public string Telex { get; set; }

    }

    [XmlRoot(ElementName = "createChannel")]
    public class CreateChannel
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "address")]
    public class Address
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedAddress")]
        public List<SharedAddress> SharedAddress { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerRelationVO")]
    public class CustomerRelationVO
    {
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public long CustomerNumber { get; set; }
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "address")]
        public Address Address { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }
        [XmlElement(ElementName = "Shahab")]
        public string Shahab { get; set; }
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "mainCellPhoneNumber")]
        public string MainCellPhoneNumber { get; set; }
        [XmlElement(ElementName = "latinCustomerType")]
        public string LatinCustomerType { get; set; }
    }

    [XmlRoot(ElementName = "customerRelations")]
    public class CustomerRelations
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerRelationVO")]
        public List<CustomerRelationVO> CustomerRelationVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositVO")]
    public class OwnerAndSignerDepositVO
    {
        [XmlElement(ElementName = "topic")]
        public string Topic { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "topicCode")]
        public string TopicCode { get; set; }
        [XmlElement(ElementName = "customerRelations")]
        public CustomerRelations CustomerRelations { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "ownerAndSignerDepositVOS")]
    public class OwnerAndSignerDepositVOS
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositVO")]
        public List<OwnerAndSignerDepositVO> OwnerAndSignerDepositVOs { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.OwnerAndSignerDepositReturnVO")]
    public class OwnerAndSignerDepositReturnVO
    {
        [XmlElement(ElementName = "ownerAndSignerDepositVOS")]
        public OwnerAndSignerDepositVOS OwnerAndSignerDepositVo { get; set; }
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

    [XmlRoot(ElementName = "updateChannel")]
    public class UpdateChannel
    {
        [XmlElement(ElementName = "code")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "status")]
    public class Status
    {
        [XmlElement(ElementName = "code")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }
}