using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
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

        public static ResultLegalInfo Create(ResponseLegalInfo data)
        {
            if (data == null)
                return null;

            return new ResultLegalInfo()
            {
                BirthDate = data.BirthDate,
                BirthState = data.BirthState,
                BookNo = data.BookNo,
                BookRow = data.BookRow,
                DeathDate = data.DeathDate,
                DeathStatus = data.DeathStatus,
                FatherName = data.FatherName,
                Gender = data.Gender,
                IdentificationNumber = data.IdentificationNumber,
                IdentifierSeri = data.IdentifierSeri,
                IdentifierSerial = data.IdentifierSerial,
                NationalCardSerial = data.NationalCardSerial,
                NationalCode = data.NationalCode,
                OfficeCode = data.OfficeCode,
                OfficeName = data.OfficeName,
                PostalCode = data.PostalCode,
                PostalCodeDescription = data.PostalCodeDescription
            };
        }
    }
}