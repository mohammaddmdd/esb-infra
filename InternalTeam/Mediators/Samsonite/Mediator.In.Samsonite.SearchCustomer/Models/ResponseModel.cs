using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Samsonite.SearchCustomer.Models
{
    public class ResponseModel
    {
        public Data Data { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
        public int? HttpStatus { get; set; }
    }

    public class Data
    {
        public int TotalPages { get; set; }
        public int TotalElements { get; set; }
        public string Pageable { get; set; }
        public bool First { get; set; }
        public bool Last { get; set; }
        public int Size { get; set; }
        public List<CustomerContent> Content { get; set; }
        public int Number { get; set; }
        public Sort Sort { get; set; }
        public int NumberOfElements { get; set; }
        public bool Empty { get; set; }
    }

    public class CustomerContent
    {
        public long? Id { get; set; }
        public int CustomerNumber { get; set; }
        public string NationalCode { get; set; }
        public string Name { get; set; }
        public int CustomerType { get; set; }
        public int? RelationType { get; set; }
        public string RelationStr { get; set; }
        public string CellphoneNumber { get; set; }
        public bool CellphoneVerified { get; set; }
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

    public class Sort
    {
        public bool Empty { get; set; }
        public bool Sorted { get; set; }
        public bool Unsorted { get; set; }
    }
}