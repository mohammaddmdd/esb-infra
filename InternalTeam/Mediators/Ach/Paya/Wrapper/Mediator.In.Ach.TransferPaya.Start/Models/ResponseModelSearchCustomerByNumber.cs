using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Ach.TransferPaya.Start.Models
{
    public partial class ResponseModelSearchCustomerByNumber
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        
        [JsonProperty("ResultData")]
        public ResultData ResultData { get; set; }
    }

    public class ResultData //: ResultDataModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string Shahab { get; set; }
        public string PostCode { get; set; }
        public string PostalCode { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string CellPhoneNumber { get; set; }
        public string Nationality{ get; set; }
        public string Name { get; set; }
        public string CustomerType { get; set; }
        public string NameDescPe { get; set; }
    }

    public partial class ResponseModelSearchCustomer
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class ResultDataModel //: ResultDataModel
    {
        public string Id { get; set; }
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }
        public string Name { get; set; }
        public string CustomerType { get; set; }
        public string RelationType { get; set; }
        public string RelationStr { get; set; }
        public string CellphoneNumber { get; set; }
        public string CellphoneVerified { get; set; }
        public string ShahabCode { get; set; }
        public string Nationality { get; set; }
        public string NationalityStr { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string PostalCode { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
