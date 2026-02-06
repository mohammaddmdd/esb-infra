using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInGreylistByCustomerNumber.Models
{
    internal class CheckIsInGreylistResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public CheckIsInGreylistResultData ResultData { get; set; }

    }
    public class CheckIsInGreylistResultData
    {
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CertificateNumber { get; set; }
        public string NationalCode { get; set; }
        public string BirthDate { get; set; }
        public string FatherName { get; set; }
        public string BirthLocation { get; set; }
        public string Nationality { get; set; }
        public string MailDate { get; set; }
        public string Number { get; set; }
        public List<string> GuiltType { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegistrationDate { get; set; }
        public string RegisterLocation { get; set; }
        public List<GrayRestriction> GrayRestrictionList { get; set; }
        public List<Mail> Mails { get; set; }
        public bool IsInList { get; set; }
        public GrayLevelModel GrayLevel { get; set; }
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
