using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models
{
    public class InputRequest
    {
        public string Nin { get; set; }

        public string Name { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string ShenasnameSeri { get; set; }

        public string ShenasnameSerial { get; set; }

        public string ShenasnameNo { get; set; }

        public string BirthDate { get; set; }

        public string Gender { get; set; }

        public string CardSeriSerial { get; set; }

        public string OfficeCode { get; set; }

        public string ShenasnameIssueDate { get; set; }

        internal void Validate()
        {
            if (Nin.Contains('-') || Nin.Contains(' ') || Nin.Length < 10 || Nin.Length >= 11 || ShenasnameSerial.Length > 6)
                throw new MediatorException("اطلاعات ورودی اشتباه است.", 1038);
        }
    }
}
