using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Models
{
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CertificateNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FatherName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Reasons { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ReferenceReporter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Nationality { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Restrictions { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<BlackListRestrictionVo> RestrictionsType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MailDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Number { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegistrationNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegistrationDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterLocation { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<MailSharedVO> Mails { get; set; }
        public bool? IsInList { get; set; }


        public static ResultData Set(CustomerBlacklistVO responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                IsInList = responseModel.BlacklistVO?.IsInList,
                CustomerNumber = responseModel.BlacklistVO?.CustomerNumber,
                FirstName = responseModel.BlacklistVO?.FirstName,
                LastName = responseModel.BlacklistVO?.LastName,
                CertificateNumber = responseModel.BlacklistVO?.CertificateNumber,
                NationalCode = responseModel.BlacklistVO?.NationalCode,
                BirthDate = responseModel.BlacklistVO?.BirthDate,
                FatherName = responseModel.BlacklistVO?.FatherName,
                Reasons = responseModel.BlacklistVO?.Reasons?.CategoryElementVO?.Select(x => x.Value).ToList(),
                ReferenceReporter = responseModel.BlacklistVO?.ReferenceReporter,
                Nationality = responseModel.BlacklistVO?.Nationality,
                Restrictions = responseModel.BlacklistVO?.Restrictions?.BlackListRestrictionVo?.Select(x => x.RestrictionValue).ToList(),
                RestrictionsType = responseModel.BlacklistVO?.Restrictions?.BlackListRestrictionVo?.Select(x => new BlackListRestrictionVo
                {
                    RestrictionCode = x.RestrictionCode,
                    RestrictionValue = x.RestrictionValue
                }).ToList(),
                MailDate = responseModel.BlacklistVO?.Mails?.MailSharedVO?.FirstOrDefault().MailDate,
                Number = responseModel.BlacklistVO?.Mails?.MailSharedVO?.FirstOrDefault().Number,
                Id = responseModel.BlacklistVO?.Mails?.MailSharedVO?.FirstOrDefault().Id,
                RegistrationNumber = responseModel.BlacklistVO?.RegistrationNumber,
                RegistrationDate = responseModel.BlacklistVO?.RegistrationDate,
                RegisterLocation = responseModel.BlacklistVO?.RegisterLocation,
                Mails = responseModel.BlacklistVO?.Mails?.MailSharedVO?.Select(x => new MailSharedVO
                {
                    Id = x.Id,
                    Number = x.Number,
                    MailDate = x.MailDate
                }).ToList()
            };
        }
    }
}