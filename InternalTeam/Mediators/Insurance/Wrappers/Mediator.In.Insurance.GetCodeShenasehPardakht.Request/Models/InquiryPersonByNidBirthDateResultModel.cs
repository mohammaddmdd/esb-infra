using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    public class InquiryPersonByNidBirthDateResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<InquiryPersonByNidBirthDateResponceModel> ResultData { get; set; }
    }

    public class InquiryPersonByNidBirthDateResponceModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public BaseResponceDataModel ResultData { get; set; }
        public object Exceptions { get; set; }
    }

    public class BaseResponceDataModel
    {
        public string NationalId { get; set; }
        public long BirthDate { get; set; }
        public long BookNo { get; set; }
        public long BookRow { get; set; }
        public int DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public int Gender { get; set; }
        public string Name { get; set; }
        public long OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public long ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public int DeathDate { get; set; }
        public string Zipcode { get; set; }
        public string Zipcode_Desc { get; set; }
    }
}



