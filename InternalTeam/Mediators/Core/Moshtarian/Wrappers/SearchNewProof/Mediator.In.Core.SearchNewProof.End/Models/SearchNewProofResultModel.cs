using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Core.SearchNewProof.End.Models
{
    public class SearchNewProofResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

    }

    public class Result
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string NationalCode { get; set; }
        public string BirthCertificateNumber { get; set; }
        public string BirthCertificateSeriaNumber { get; set; }
        public string BirthDate { get; set; }
        public string CellPhoneNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string PostalCode { get; set; }
        public string Type { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string MainStreet { get; set; }
        public string Alley { get; set; }
        public string Plaque { get; set; }
        public string Floor { get; set; }
        public string Unit { get; set; }
        public string Telex { get; set; }
        public List<NewProof> NewProof { get; set; }
        public string ErrorMessage { get; set; }
        public List<string> OnlineDepositNumbers { get; set; }
    }
    public class NewProof
    {
        public string NewProofNumber { get; set; }
        public List<string> Base64ImageList { get; set; }

    }
}
