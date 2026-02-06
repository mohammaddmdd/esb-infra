using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultLegalInfo
    {
        public string FatherName { get; set; }

        public string IdentificationNumber { get; set; }

        public string BirthState { get; set; }

        public string DeathStatus { get; set; }

        public string BirthDate { get; set; }

        public string DeathDate { get; set; }

        public string Gender { get; set; }

        public string IdentifierSerial { get; set; }

        public string IdentifierSeri { get; set; }

        public long? PostalCode { get; set; }

        public string PostalCodeDescription { get; set; }

        public long? BookNo { get; set; }

        public long? BookRow { get; set; }

        public long? OfficeCode { get; set; }

        public string OfficeName { get; set; }

        public string NationalCardSerial { get; set; }

        public string NationalCode { get; set; }

        public static ResultLegalInfo Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultLegalInfo() { };
        }
    }
}