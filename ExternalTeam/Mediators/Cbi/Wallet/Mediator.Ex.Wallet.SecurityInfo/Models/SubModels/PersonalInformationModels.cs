using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{

    public class PersonalInformationResponse
    {
        [JsonProperty("personFullName")]
        public string PersonFullName { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("personalDepositNo")]
        public string PersonalDepositNo { get; set; }

        [JsonProperty("personalTokenNo")]
        public string PersonalTokenNo { get; set; }

        [JsonProperty("personalCreateDate")]
        public long? PersonalCreateDate { get; set; }

        [JsonProperty("personalAccount")]
        public List<PersonalAccountResponse> PersonalAccount { get; set; }
    }

    public class PersonalInformationResult
    {
        public string PersonFullName { get; set; }
        public string NationalCode { get; set; }
        public string PersonalDepositNo { get; set; }
        public string PersonalTokenNo { get; set; }
        public long? PersonalCreateDate { get; set; }
        public List<PersonalAccountResult> PersonalAccount { get; set; }

        public static PersonalInformationResult Create(MessageResponse response)
        {
            if (response?.Data?.ResultSet?.Output?.PersonalDto is null)
                return null;

            var personalDto = response.Data.ResultSet.Output.PersonalDto;
            return new PersonalInformationResult()
            {
                NationalCode = personalDto.NationalCode,
                PersonalAccount = personalDto.PersonalAccount != null && personalDto.PersonalAccount.Any() ? personalDto.PersonalAccount.Select(PersonalAccountResult.Create).ToList() : null,
                PersonalCreateDate = personalDto.PersonalCreateDate,
                PersonalDepositNo = personalDto.PersonalDepositNo,
                PersonalTokenNo = personalDto.PersonalTokenNo,
                PersonFullName = personalDto.PersonFullName
            };
        }
    }
}
