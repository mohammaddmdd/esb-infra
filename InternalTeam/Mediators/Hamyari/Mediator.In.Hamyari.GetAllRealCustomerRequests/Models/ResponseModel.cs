using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Hamyari.GetAllRealCustomerRequests.Models
{
    public class ResponseModel
    {
        public List<Response> Response { get; set; }
        public object ModelStateErrors { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
    public class Response
    {
        [JsonProperty("faName")]
        public string FaName { get; set; }

        [JsonProperty("faLastName")]
        public string FaLastName { get; set; }

        [JsonProperty("enName")]
        public string EnName { get; set; }

        [JsonProperty("enLastName")]
        public string EnLastName { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("shomarehShenasnameh")]
        public string ShomarehShenasnameh { get; set; }

        [JsonProperty("birthPlace")]
        public string BirthPlace { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("sodoorShenasnameh")]
        public string SodoorShenasnameh { get; set; }

        [JsonProperty("serialShenasnameh")]
        public string SerialShenasnameh { get; set; }

        [JsonProperty("hozehShenasnameh")]
        public string HozehShenasnameh { get; set; }

        [JsonProperty("nationality")]
        public string Nationality { get; set; }

        [JsonProperty("religion")]
        public string Religion { get; set; }

        [JsonProperty("serialNationalCard")]
        public string SerialNationalCard { get; set; }

        [JsonProperty("occupation")]
        public string Occupation { get; set; }

        [JsonProperty("isWoman")]
        public bool? IsWoman { get; set; }

        [JsonProperty("isMarried")]
        public bool? IsMarried { get; set; }

        [JsonProperty("isMoghim")]
        public bool? IsMoghim { get; set; }

        [JsonProperty("education")]
        public string Education { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("jobDescription")]
        public string JobDescription { get; set; }

        [JsonProperty("noeShenasnameh")]
        public string NoeShenasnameh { get; set; }

        [JsonProperty("homeAddressModel")]
        public AddressModel HomeAddressModel { get; set; }

        [JsonProperty("workAddressModel")]
        public AddressModel WorkAddressModel { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("createTime")]
        public string CreateTime { get; set; }

        [JsonProperty("stateTime")]
        public string StateTime { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("commentForCustomer")]
        public string CommentForCustomer { get; set; }

        [JsonProperty("agentBranchCode")]
        public string AgentBranchCode { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("creatorPanelType")]
        public string CreatorPanelType { get; set; }

        [JsonProperty("approverSupervisor")]
        public BaseClass ApproverSupervisor { get; set; }

        [JsonProperty("project")]
        public BaseClass Project { get; set; }

        [JsonProperty("banker")]
        public BaseClass Banker { get; set; }

        [JsonProperty("creatorKanon")]
        public BaseClass CreatorKanon { get; set; }

        [JsonProperty("creatorHamyar")]
        public BaseClass CreatorHamyar { get; set; }

        [JsonProperty("creatorDesk")]
        public BaseClass CreatorDesk { get; set; }

        [JsonProperty("referenceKanon")]
        public BaseClass ReferenceKanon { get; set; }

        [JsonProperty("referenceHamyar")]
        public BaseClass ReferenceHamyar { get; set; }

        [JsonProperty("referenceDesk")]
        public BaseClass ReferenceDesk { get; set; }

        [JsonProperty("requestVersion")]
        public string RequestVersion { get; set; }
    }
    public class BaseClass
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
    public class AddressModel
    {
        [JsonProperty("province")]
        public Province Province { get; set; }

        [JsonProperty("city")]
        public City City { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("alley")]
        public string Alley { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("floor")]
        public string Floor { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("phone1")]
        public string Phone1 { get; set; }

        [JsonProperty("phone2")]
        public string Phone2 { get; set; }

        [JsonProperty("fax")]
        public string Fax { get; set; }
    }
    public class City
    {
        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("provinceId")]
        public int? ProvinceId { get; set; }
    }
    public class Province
    {
        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}

