namespace Mediator.In.Cms.IssueAndSellGiftCard.Models
{
    public class ResultDataModel
    {
        public string TextOnGiftCard { get; set; }
        public string PANPart1 { get; set; }
        public string PANPart2 { get; set; }
        public string PANPart3 { get; set; }
        public string PANPart4 { get; set; }
        public string CVV2 { get; set; }
        public string Track1 { get; set; }
        public string Track2 { get; set; }
        public string Track3 { get; set; }
        public string IssueDate { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Track1AdditionalField { get; set; }
        public string Track3AdditionalField { get; set; }
        public string CardNumber { get; set; }
        public string CRN { get; set; }
        public string AccountType { get; set; }
        public string CustomerNumber { get; set; }
        public string EnglishName { get; set; }
        public string PersianName { get; set; }
        public string NationalId { get; set; }
        public string CardGroupName { get; set; }
        public string EnforcingBranchCode { get; set; }
        public string EncryptedExpireDate { get; set; }
        public string[] DocNumbers { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TextOnGiftCard = responseModel.TextOnGiftCard,
                PANPart1 = responseModel.PANPart1,
                PANPart2 = responseModel.PANPart2,
                PANPart3 = responseModel.PANPart3,
                PANPart4 = responseModel.PANPart4,
                CVV2 = responseModel.CVV2,
                Track1 = responseModel.Track1,
                Track2 = responseModel.Track2,
                Track3 = responseModel.Track3,
                IssueDate = responseModel.IssueDate,
                BranchCode = responseModel.BranchCode,
                BranchName = responseModel.BranchName,
                Track1AdditionalField = responseModel.Track1AdditionalField,
                Track3AdditionalField = responseModel.Track3AdditionalField,
                CardNumber = responseModel.PAN,
                CRN = responseModel.CRN,
                AccountType = responseModel.AccountType,
                CustomerNumber = responseModel.CifNO,
                EnglishName = responseModel.EnglishName,
                PersianName = responseModel.PersianName,
                NationalId = responseModel.NationalId,
                CardGroupName = responseModel.CardGroupName,
                EnforcingBranchCode = responseModel.EnforcingBranchCode,
                EncryptedExpireDate = responseModel.EncryptedExpireDate,
                DocNumbers = responseModel.DocNumbers
            };
        }
    }
}
