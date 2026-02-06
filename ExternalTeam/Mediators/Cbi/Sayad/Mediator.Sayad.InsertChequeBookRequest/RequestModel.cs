using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Sayad.InsertChequeBookRequest
{
    internal class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:35)=>1114")]
        public string RequestCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:7)=>1114")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:255)=>1114")]
        public string BranchName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:255)=>1114")]
        public string OwnerBranchName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerBranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<AccountHolder> AccountHolderDto { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:26)=>1114")]
        public string IBAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int SheetCount { get; set; }

        [JsonProperty(Required = Required.Always)]        
        public int PrinteryStatus { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MediaType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountNumber { get; set; }

        internal void ValidateModel()
        {
            var errorList = new List<ErrorItem>();

            for (var i = 0; i < AccountHolderDto.Count; i++)
            {
                if (AccountHolderDto[i].IdentifierType.ToLower() == "nationalcode" && (string.IsNullOrEmpty(AccountHolderDto[i].IssueSerial) ||
                                                                                       string.IsNullOrEmpty(AccountHolderDto[i].IssueSeries)))
                {
                    errorList.Add(new ErrorItem { Code = 3069, ParamPath = $"AccountHolderDto[{i}].IssueSerial", ParamName = "IssueSerial" });
                    errorList.Add(new ErrorItem { Code = 3069, ParamPath = $"AccountHolderDto[{i}].IssueSeries", ParamName = "IssueSeries" });
                }
                if (!string.IsNullOrEmpty(AccountHolderDto[i].GenderType) && !new[] { "male", "female" }.Contains(AccountHolderDto[i].GenderType.ToLower()))
                    errorList.Add(new ErrorItem { Code = 1194, ParamPath = $"AccountHolderDto[{i}].GenderType", ParamName = "GenderType" });
            }

            if (errorList.Any())
                throw new MediatorException("BadInput", 1038, errorList);
        }
    }

    class AccountHolder
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1114")]
        public string FirstName { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:255)=>1114")]
        public string LastName { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:255)=>1114")]
        public string Name { get; set; }

        [JsonProperty(Required = Required.Always)]        
        public int PartyType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentifierType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(7:13)=>1114")]
        public string Identifier { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1194")]
        public int BirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:5)=>1114")]
        public string CityCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:255)=>1114")]
        public string CityName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2230;Length(:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AccountRoleTypeCode { get; set; }

        public string GenderType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ShareOfAccount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:255)=>1114")]
        public string FatherName { get; set; }

        public string IssueSerial { get; set; }

        public string IssueSeries { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PostCode { get; set; }

    }

    //public enum IdentifierList
    //{
    //    NationalCode = 1,
    //    NationalID = 2,
    //    ForeignID = 3
    //}

    //public enum Mediatype
    //{
    //    BANS,
    //    CHD,
    //    CHS,
    //    CHT
    //}
}
