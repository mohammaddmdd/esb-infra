using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultCustomerProfile
    {

        public long? Version { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string NationalCodeVerified { get; set; }

        public string Gender { get; set; }

        public string NickName { get; set; }

        public string BirthDate { get; set; }

        public long? FollowingCount { get; set; }

        public string JoinDate { get; set; }

        public string CellphoneNumber { get; set; }

        public long? UserId { get; set; }

        public bool? Guest { get; set; }

        public bool? ChatSendEnable { get; set; }

        public bool? ChatReceiveEnable { get; set; }

        public string Username { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public ResultLegalInfo LegalInfo { get; set; }

        public ResultFinancialLevel FinancialLevel { get; set; }

        public string ReadOnlyFields { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string ShahabCode { get; set; }

        public bool? RegisteredInSayyah { get; set; }
        public ResultAddress Address { get; set; }

        public string Iban { get; set; }

        public bool? Master { get; set; }

     
        public static ResultCustomerProfile Create(ResponceCustomerProfile data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCustomerProfile()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                CellphoneNumber = data.CellphoneNumber,
                ChatReceiveEnable = data.ChatReceiveEnable,
                ChatSendEnable = data.ChatSendEnable,
                Email = data.Email,
                FollowingCount = data.FollowingCount,
                Gender = data.Gender,
                Guest = data.Guest,
                Name = data.Name,
                NationalCodeVerified = data.NationalCodeVerified,
                NickName = data.NickName,
                PasargadCustomerNumber = data.PasargadCustomerNumber,
                ReadOnlyFields = data.ReadOnlyFields,
                RegisteredInSayyah = data.RegisteredInSayyah,
                ShahabCode = data.ShahabCode,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                UserId = data.UserId,
                Username = data.Username,
                Version = data.Version,
                BirthDate = data.BirthDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateFormat, logger),
                JoinDate = data.JoinDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                LegalInfo = ResultLegalInfo.Create(data.LegalInfo, logger),
                FinancialLevel = ResultFinancialLevel.Create(data.FinancialLevelServer),
                Address = ResultAddress.Create(data.AddressServer),
                Iban = data.Sheba,
                Master = data.Master
                
                
            };
        }
    }
}
