using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultLegalInfo
    {

        public string FatherName { get; set; }

        public string IdentificationNumber { get; set; }

        public string DeathStatus { get; set; }

        public string BirthDate { get; set; }

        public string Gender { get; set; }

        public string IdentifierSerial { get; set; }

        public string IdentifierSeri { get; set; }

        public long? PostalCode { get; set; }

        public string PostalCodeDescription { get; set; }

        public long? BookNo { get; set; }

        public long? OfficeCode { get; set; }

        public string OfficeName { get; set; }

        public string NationalCode { get; set; }

        public string DeathDate { get; set; }

        public ResultCustomerJob CustomerJob { get; set; }

        public ResultCustomerEducation CustomerEducation { get; set; }

        public static ResultLegalInfo Create(ResponseLegalInfo data , ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultLegalInfo()
            {
                BirthDate = data.BirthDate,//.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateFormat, logger),
                BookNo = data.BookNo,
                DeathStatus = data.DeathStatus,
                FatherName = data.FatherName,
                Gender = data.Gender,
                IdentificationNumber = data.IdentificationNumber,
                IdentifierSeri = data.IdentifierSeri,
                IdentifierSerial = data.IdentifierSerial,
                NationalCode = data.NationalCode,
                OfficeCode = data.OfficeCode,
                OfficeName = data.OfficeName,
                PostalCode = data.PostalCode,
                PostalCodeDescription = data.PostalCodeDescription,
                CustomerEducation = ResultCustomerEducation.Create(data.CustomerEducation),
                CustomerJob = ResultCustomerJob.Create(data.CustomerJob),
                DeathDate = data.DeathDate


            };
        }
    }
}