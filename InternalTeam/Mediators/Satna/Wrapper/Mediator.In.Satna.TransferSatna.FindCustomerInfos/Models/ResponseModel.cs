using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Satna.TransferSatna.FindCustomerInfos.Models
{
    public partial class ResponseModelSearchCustomerByNumber
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("ResultData")]
        public ResultData ResultData { get; set; }
    }

    public class ResultData 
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
        public string Nationality { get; set; }
        public string Name { get; set; }
        public string CustomerType { get; set; }
        public string NameDescPe { get; set; }
    }
}