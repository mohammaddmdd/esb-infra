using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.BaseAgent.Models.SubModels
{
    public class BaseAgentInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long UnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long TerminalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long SoftwareId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long NetworkId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:15)=>1114")]
        public string IpAddress { get; set; }

        public int? TerminalLock { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string SerialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1114")]
        public string LocalAddress { get; set; }

        public long? LocationId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CassetteNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:64)=>1114")]
        public string DeviceName { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public long? FailedJournalCount { get; set; }

        public bool? AntiSkim { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:300)=>1114")]
        public string Address { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:300)=>1114")]
        public string Description { get; set; }

        public long? ActivePosition { get; set; }

        public long? InActivePosition { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string DeploymentDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string UnDeploymentDate { get; set; }

        public int? CommunicationType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:64)=>1114")]
        public string AccountNumber { get; set; }

        public long? DistanceFromBranch { get; set; }

        public string OMSID { get; set; }

        public long? TerminalNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:11)=>1114")]
        public string ATMGuardSimNo { get; set; }

    }

    public class BaseAgentOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long UnitNumber { get; set; }

        public long TerminalId { get; set; }

        public long SoftwareId { get; set; }

        public long NetworkId { get; set; }

        public string IpAddress { get; set; }

        public int? TerminalLock { get; set; }

        public string SerialNumber { get; set; }

        public bool IsDeleted { get; set; }

        public string LocalAddress { get; set; }

        public long? LocationId { get; set; }

        public long? Id { get; set; }

        public int? CassetteNumber { get; set; }

        public string DeviceName { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public long? FailedJournalCount { get; set; }

        public bool? AntiSkim { get; set; }

        public string Address { get; set; }

        public string Description { get; set; }

        public long? ActivePosition { get; set; }

        public long? InActivePosition { get; set; }

        public string DeploymentDate { get; set; }

        public string UnDeploymentDate { get; set; }

        public int? CommunicationType { get; set; }

        public string AccountNumber { get; set; }

        public long? DistanceFromBranch { get; set; }

        public string OMSID { get; set; }

        public long? TerminalNumber { get; set; }

        public string ATMGuardSimNo { get; set; }


        public static BaseAgentOutput Set(BaseAgentInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseAgentOutput
            {
                Operation = inputRequest.Operation,
                UnitNumber = inputRequest.UnitNumber,
                TerminalId = inputRequest.TerminalId,
                SoftwareId = inputRequest.SoftwareId,
                NetworkId = inputRequest.NetworkId,
                IpAddress = inputRequest.IpAddress,
                TerminalLock = inputRequest.TerminalLock ?? 0,
                SerialNumber = inputRequest.SerialNumber,
                IsDeleted = inputRequest.IsDeleted,
                LocalAddress = inputRequest.LocalAddress,
                LocationId = inputRequest.LocationId,
                Id = inputRequest.Id,
                CassetteNumber = inputRequest.CassetteNumber,
                DeviceName = inputRequest.DeviceName,
                Latitude = inputRequest.Latitude,
                Longitude = inputRequest.Longitude,
                FailedJournalCount = inputRequest.FailedJournalCount,
                AntiSkim = inputRequest.AntiSkim,
                Address = inputRequest.Address,
                Description = inputRequest.Description,
                ActivePosition = inputRequest.ActivePosition,
                InActivePosition = inputRequest.InActivePosition,
                DeploymentDate = inputRequest.DeploymentDate,
                UnDeploymentDate = inputRequest.UnDeploymentDate,
                CommunicationType = inputRequest.CommunicationType,
                AccountNumber = inputRequest.AccountNumber,
                DistanceFromBranch = inputRequest.DistanceFromBranch,
                OMSID = inputRequest.OMSID,
                TerminalNumber = inputRequest.TerminalNumber,
                ATMGuardSimNo = inputRequest.ATMGuardSimNo
            };
        }
    }
}
