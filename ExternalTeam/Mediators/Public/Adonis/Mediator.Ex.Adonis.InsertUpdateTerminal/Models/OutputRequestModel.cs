using Newtonsoft.Json;

namespace Mediator.Ex.Adonis.InsertUpdateTerminal.Models
{
    public class OutputRequest
    {
        [JsonProperty("TerminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("TerminalName")]
        public string TerminalName { get; set; }

        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("TerminalGroup")]
        public string TerminalGroup { get; set; }

        [JsonProperty("TerminalModel")]
        public string TerminalModel { get; set; }

        [JsonProperty("TerminalBranch")]
        public string TerminalBranch { get; set; }

        [JsonProperty("BranchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("BranchAddress")]
        public string BranchAddress { get; set; }

        [JsonProperty("AtmAddress")]
        public string AtmAddress { get; set; }

        [JsonProperty("IsActive")]
        public bool IsActive { get; set; }

        [JsonProperty("Region")]
        public string Region { get; set; }

        [JsonProperty("City")]
        public string City { get; set; }

        [JsonProperty("State")]
        public string State { get; set; }

        [JsonProperty("StateBranch")]
        public string StateBranch { get; set; }

        [JsonProperty("Longitude")]
        public decimal Longitude { get; set; }

        [JsonProperty("Latitude")]
        public decimal Latitude { get; set; }

        [JsonProperty("OfficeHours")]
        public bool? OfficeHours { get; set; }

        [JsonProperty("InstallationDate")]
        public string InstallationDate { get; set; }

        [JsonProperty("ContractType")]
        public string ContractType { get; set; }

        [JsonProperty("CareStatus")]
        public string CareStatus { get; set; }

        [JsonProperty("DevicePlace")]
        public string DevicePlace { get; set; }

        [JsonProperty("Producer")]
        public string Producer { get; set; }

        [JsonProperty("BranchFirstATM")]
        public bool? BranchFirstATM { get; set; }

        [JsonProperty("Ip")]
        public string Ip { get; set; }

        [JsonProperty("RelocationDateTime")]
        public string RelocationDateTime { get; set; }

        internal static OutputRequest Create(InputRequest input)
        {
            if (input == null)
                return null;

            return new OutputRequest()
            {
                TerminalNumber = input.TerminalNumber,
                TerminalName = input.TerminalName,
                SerialNumber = input.SerialNumber,
                TerminalGroup = input.TerminalGroup,
                TerminalModel = input.TerminalModel,
                TerminalBranch = input.TerminalBranch,
                BranchCode = input.BranchCode,
                BranchAddress = input.BranchAddress,
                AtmAddress = input.AtmAddress,
                IsActive = input.IsActive,
                Region = input.Region,
                City = input.City,
                State = input.State,
                StateBranch = input.StateBranch,
                Longitude = input.Longitude,
                Latitude = input.Latitude,
                OfficeHours = input.OfficeHours,
                InstallationDate = input.InstallationDate,
                ContractType = input.ContractType,
                CareStatus = input.CareStatus,
                DevicePlace = input.DevicePlace,
                Producer = input.Producer,
                BranchFirstATM = input.BranchFirstATM,
                Ip = input.Ip,
                RelocationDateTime = input.RelocationDateTime
            };
        }
    }
}
