using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Hamyari.CreateRealCustomer
{
    public class HamyariRequestModel
    {
        public string faName { get; set; }

        public string faLastName { get; set; }

        public string fatherName { get; set; }

        public string shomarehShenasnameh { get; set; }

        public string birthPlace { get; set; }

        public string birthDate { get; set; }

        public string nationalCode { get; set; }

        public string sodoorShenasnameh { get; set; }

        public string hozehShenasnameh { get; set; }

        public string nationality { get; set; }

        public string religion { get; set; }

        public bool isWoman { get; set; }

        public bool isMarried { get; set; }

        public bool isMoghim { get; set; }

        public string education { get; set; }

        public string hamyarCode { get; set; }

        public string enName { get; set; }

        public string enLastName { get; set; }

        public HamyariSerialShenasnameh serialShenasnameh { get; set; }

        public string serialNationalCard { get; set; }

        public string occupation { get; set; }

        public string mobile { get; set; }

        public string email { get; set; }

        public HomeAddress homeAddress { get; set; }

        public string jobDescription { get; set; }
    }


    public class HamyariSerialShenasnameh
    {
        [JsonProperty(Required = Required.Always)]
        public string noeShensname { get; set; }
        public string numberSerial { get; set; }
        public string alphabetSerial { get; set; }
        public string serialSection1 { get; set; }
        public string serialSection2 { get; set; }
        public string textSerial { get; set; }
    }
    class HamyariRequestModelWithWorkAddress : HamyariRequestModel
    {
        public WorkAddress workAddress { get; set; }
    }
}
