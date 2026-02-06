using Newtonsoft.Json;

namespace Mediator.In.Hamyari.GetLegalCustomerInformation.Models
{
    public class ResponseModel
    {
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
        public ApproverSupervisor ApproverSupervisor { get; set; }

        [JsonProperty("project")]
        public ApproverSupervisor Project { get; set; }

        [JsonProperty("banker")]
        public ApproverSupervisor Banker { get; set; }

        [JsonProperty("creatorKanon")]
        public ApproverSupervisor CreatorKanon { get; set; }

        [JsonProperty("creatorHamyar")]
        public ApproverSupervisor CreatorHamyar { get; set; }

        [JsonProperty("creatorDesk")]
        public ApproverSupervisor CreatorDesk { get; set; }

        [JsonProperty("referenceKanon")]
        public ApproverSupervisor ReferenceKanon { get; set; }

        [JsonProperty("referenceHamyar")]
        public ApproverSupervisor ReferenceHamyar { get; set; }

        [JsonProperty("referenceDesk")]
        public ApproverSupervisor ReferenceDesk { get; set; }

        [JsonProperty("requestVersion")]
        public string RequestVersion { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("registerationLocationCity")]
        public string RegisterationLocationCity { get; set; }

        [JsonProperty("customerType")]
        public string CustomerType { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("companyType")]
        public string CompanyType { get; set; }

        [JsonProperty("registeryUnit")]
        public string RegisteryUnit { get; set; }

        [JsonProperty("economicalSectionCode")]
        public string EconomicalSectionCode { get; set; }

        [JsonProperty("assets")]
        public string Assets { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("registerationNo")]
        public string RegisterationNo { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("addressModel")]
        public AddressModel AddressModel { get; set; }
        
        [JsonProperty("email")]
        public string Email { get; set; }
        
        [JsonProperty("cellphoneNo")]
        public string CellphoneNo { get; set; }
        
        [JsonProperty("contactNumber")]
        public string ContactNumber { get; set; }

        [JsonProperty("legalCustomerRelationModels")]
        public List<LegalCustomerRelationModels> LegalCustomerRelationModels { get; set; }
       
    }

    public class ErrorResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
        
        [JsonProperty("modelStateErrors")]
        public object ModelStateErrors { get; set; }
    }

    public class ApproverSupervisor
    {
        [JsonProperty("status")]
        public string Status { get; set; }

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

    public class Province 
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class City
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("provinceId")]
        public string ProvinceId { get; set; }
    }

    public class LegalCustomerRelationModels
    {
        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("relationType")]
        public string RelationType { get; set; }

        [JsonProperty("startDate")]
        public string StartDate { get; set; }

        [JsonProperty("endDate")]
        public string EndDate { get; set; }

    }

    public class ModelStateError
    {
        public string MyProperty { get; set; }
    }
}
