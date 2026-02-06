using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models.SubModels
{
    public class ResultData
    {
        public List<string> RegCases { get; set; }

        public List<string> BaseDocuments { get; set; }

        public List<string> FollowerDocuments { get; set; }

        public bool? Succseed { get; set; }

        public string NationalRegisterNo { get; set; }

        public string DocumentType { get; set; }

        public string DocumentTypeCode { get; set; }

        public bool? HasPermission { get; set; }

        public bool? ExistDocument { get; set; }

        public string Description { get; set; }

        public string ScriptoriumName { get; set; }

        public string SignGetterTitle { get; set; }

        public string SignSubject { get; set; }

        public string DocumentDate { get; set; }

        public string CaseClasifyNo { get; set; }

        public string ImpotrtantAnnexText { get; set; }

        public string DocumentImage { get; set; }

        public string DocumentImageBase64 { get; set; }

        public string AdvocacyendDate { get; set; }

        public List<PersonInquiryResult> FindPersonInquiryList { get; set; }

        public static ResultData Set(Data data)
        {
            if (data is null) return null;

            return new ResultData
            {
                RegCases = data.RegCases,
                Succseed = data.Succseed,
                Description = data.Description,
                SignSubject = data.SignSubject,
                DocumentDate = data.DocumentDate,
                DocumentType = data.DocumentType,
                ExistDocument = data.ExistDocument,
                BaseDocuments = data.BaseDocuments,
                CaseClasifyNo = data.CaseClasifyNo,
                DocumentImage = data.DocumentImage,
                HasPermission = data.HasPermission,
                AdvocacyendDate = data.AdvocacyendDate,
                SignGetterTitle = data.SignGetterTitle,
                ScriptoriumName = data.ScriptoriumName,
                DocumentTypeCode = data.DocumentTypeCode,
                FollowerDocuments = data.FollowerDocuments,
                NationalRegisterNo = data.NationalRegisterNumber,
                DocumentImageBase64 = data.DocumentImageBase64,
                ImpotrtantAnnexText = data.ImpotrtantAnnexText,
                FindPersonInquiryList = data.FindPersonInqueryList.AnyNotNull() ? data.FindPersonInqueryList.Select(PersonInquiryResult.Create).ToList() : null,
            };
        }
    }
}
