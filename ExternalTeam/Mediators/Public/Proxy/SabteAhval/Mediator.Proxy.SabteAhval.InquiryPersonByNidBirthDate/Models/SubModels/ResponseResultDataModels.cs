

using System.Collections.Generic;

namespace Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models.SubModels
{
    public class ResponseResultData
    {
        public string NationalId { get; set; }
        public string BirthDate { get; set; }
        public string BookNo { get; set; }
        public List<string> BookRow { get; set; }
        public List<string> DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public string Gender { get; set; }
        public string Name { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public string DeathDate { get; set; }
        public string Zipcode { get; set; }
        public string Zipcode_Desc { get; set; }

        public object Exceptions { get; set; }
    }
}
