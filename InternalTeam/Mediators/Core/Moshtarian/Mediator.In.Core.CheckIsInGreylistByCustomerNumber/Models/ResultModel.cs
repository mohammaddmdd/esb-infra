using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel),
            }.ToJson();
        }
    }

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
        public string BirthLocation { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Nationality { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MailDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Number { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> GuiltType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegistrationNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegistrationDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterLocation { get; set; }
        public List<GrayRestriction> GrayRestrictionList { get; set; }
        public List<Mail> Mails { get; set; }
        public bool IsInList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GrayLevelModel GrayLevel { get; set; }

        public static ResultData Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                CustomerNumber = responseModel?.BlacklistVO?.CustomerNumber,
                FirstName = responseModel?.BlacklistVO?.FirstName,
                LastName = responseModel?.BlacklistVO?.LastName,
                CertificateNumber = responseModel?.BlacklistVO?.CertificateNumber,
                NationalCode = responseModel?.BlacklistVO?.NationalCode,
                BirthDate = responseModel?.BlacklistVO?.BirthDate,
                FatherName = responseModel?.BlacklistVO?.FatherName,
                BirthLocation = responseModel?.BlacklistVO?.BirthLocation,
                Nationality = responseModel?.BlacklistVO?.Nationality,
                MailDate = responseModel?.BlacklistVO?.Mails?.MailSharedVO?.FirstOrDefault()?.MailDate,
                Number = responseModel?.BlacklistVO?.Mails?.MailSharedVO?.FirstOrDefault()?.Number,
                GuiltType = responseModel?.BlacklistVO?.GuiltType?.CategoryElementVO?.Select(x => x.Value).ToList(),
                RegistrationNumber = responseModel?.BlacklistVO?.RegistrationNumber,
                RegistrationDate = responseModel?.BlacklistVO?.RegistrationDate,
                RegisterLocation = responseModel?.BlacklistVO?.RegisterLocation,
                GrayRestrictionList = responseModel?.BlacklistVO?.GrayRestrictionList?.GrayRestrictionVO?.Select(x => new GrayRestriction { 
                  SubSystemCode = x.SubSystemCode,
                  SubSystemValue = x.SubSystemValue,
                  TypeCode = x.TypeCode,
                  TypeValue = x.TypeCode
                }
                ).ToList(),
                Mails = responseModel?.BlacklistVO?.Mails?.MailSharedVO?.Select(x => new Mail
                {
                    Id = x.Id,
                    MailDate = x.MailDate,
                    Number = x.Number
                }).ToList(),
                IsInList = responseModel?.BlacklistVO?.IsInList !=null? (bool)responseModel?.BlacklistVO?.IsInList:false,
                GrayLevel = string.IsNullOrEmpty(responseModel?.BlacklistVO?.GrayLevel?.Code)&& 
                string.IsNullOrEmpty(responseModel?.BlacklistVO?.GrayLevel?.Id) && string.IsNullOrEmpty(responseModel?.BlacklistVO?.GrayLevel?.Value)?null:
                new GrayLevelModel {  Code = responseModel?.BlacklistVO?.GrayLevel?.Code,
                Id = responseModel?.BlacklistVO?.GrayLevel?.Id,
                Value = responseModel?.BlacklistVO?.GrayLevel?.Value}
            };
        }
    }

    public class GrayRestriction
    {
        public string SubSystemValue { get; set; }
        public string TypeValue { get; set; }
        public string SubSystemCode { get; set; }
        public string TypeCode { get; set; }
    }

    public class Mail
    {
        public string Id { get; set; }
        public string MailDate { get; set; }
        public string Number { get; set; }
    }

    public class GrayLevelModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }
}
