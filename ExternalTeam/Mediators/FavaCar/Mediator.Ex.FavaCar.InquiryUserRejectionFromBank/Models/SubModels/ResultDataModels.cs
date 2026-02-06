namespace Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Models.SubModels
{
    public class ResultData
    {
        public string NationalCode { get; set; }

        public string DateTime { get; set; }

        public string ShebaNumber { get; set; }

        public string AccountNumber { get; set; }

        public long? Price { get; set; }

        public static ResultData Create(UserRejectionFromBankResponse response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                AccountNumber = response.AccountNumber?.Trim(),
                DateTime = response.Datetime?.Trim(),
                NationalCode = response.NationalCode?.Trim(),
                ShebaNumber = response.ShebaNumber?.Trim(),
                Price = response.Price
            };
        }
    }
}
