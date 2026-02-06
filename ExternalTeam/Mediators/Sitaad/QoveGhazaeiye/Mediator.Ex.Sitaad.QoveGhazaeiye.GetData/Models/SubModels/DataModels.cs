using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models.SubModels
{
    public class Data
    {
        [JsonProperty("RegCases")]
        public List<string> RegCases { get; set; }

        [JsonProperty("BaseDocuments")]
        public List<string> BaseDocuments { get; set; }

        [JsonProperty("FollowerDocuments")]
        public List<string> FollowerDocuments { get; set; }

        [JsonProperty("succseed")]
        public bool? Succseed { get; set; }

        [JsonProperty("NationalRegisterNo")]
        public string NationalRegisterNumber { get; set; }        

        [JsonProperty("DocType")]
        public string DocumentType { get; set; } 
        
        [JsonProperty("DocType_code")]
        public string DocumentTypeCode { get; set; }      
        
        [JsonProperty("HasPermission")]
        public bool? HasPermission { get; set; }   
        
        [JsonProperty("ExistDoc")]
        public bool? ExistDocument { get; set; }  
        
        [JsonProperty("Desc")]
        public string Description { get; set; }

        [JsonProperty("ScriptoriumName")]
        public string ScriptoriumName { get; set; }

        [JsonProperty("SignGetterTitle")]
        public string SignGetterTitle { get; set; }        
               
        [JsonProperty("SignSubject")]
        public string SignSubject { get; set; }

        [JsonProperty("DocDate")]
        public string DocumentDate { get; set; }
        
        [JsonProperty("CaseClasifyNo")]
        public string CaseClasifyNo { get; set; }

        [JsonProperty("ImpotrtantAnnexText")]
        public string ImpotrtantAnnexText { get; set; }

        [JsonProperty("DocImage")]
        public string DocumentImage { get; set; }

        [JsonProperty("DocImage_Base64")]
        public string DocumentImageBase64 { get; set; }

        [JsonProperty("ADVOCACYENDDATE")]
        public string AdvocacyendDate { get; set; }

        [JsonProperty("lstFindPersonInQuery")]
        public List<PersonInquiry> FindPersonInqueryList { get; set; }
    }
}
