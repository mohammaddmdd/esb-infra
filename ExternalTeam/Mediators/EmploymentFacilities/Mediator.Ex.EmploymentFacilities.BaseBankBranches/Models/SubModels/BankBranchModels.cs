
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseBankBranches.Models.SubModels
{
    public class BankBranchResponse
    {
        [JsonProperty("idBaseProvince")]
        public long? IsBaseProvince { get; set; }

        [JsonProperty("idBaseBankBranch")]
        public long? IdBaseBankBranch { get; set; }

        [JsonProperty("nameBranch")]
        public string NameBranch { get; set; }

        [JsonProperty("nameProvince")]
        public string NameProvince { get; set; }

        [JsonProperty("nameCounty")]
        public string NameCounty { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("nameSupervisionBranch")]
        public string NameSupervisionBranch { get; set; }
    }

    public class BankBranchResult
    {
        public long? IsBaseProvince { get; set; }

        public long? IdBaseBankBranch { get; set; }

        public string BranchName { get; set; }

        public string CountyName { get; set; }

        public string ProvinceName { get; set; }

        public string BranchCode { get; set; }

        public string SupervisionBranchName { get; set; }

        public static BankBranchResult Set(BankBranchResponse data)
        {
            return new BankBranchResult
            {
                BranchCode=data.BranchCode,
                CountyName = data.NameCounty,
                BranchName = data.NameBranch,
                ProvinceName = data.NameProvince,
                IsBaseProvince = data.IsBaseProvince,
                IdBaseBankBranch = data.IdBaseBankBranch,
                SupervisionBranchName = data.NameSupervisionBranch,
            };
        }
    }
}
