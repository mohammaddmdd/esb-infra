namespace Mediator.In.Core.AddAssuranceToFileIb1.Models
{
    public class ResultDataModel
    {
        public string AssuranceSerial { get; set; }
        public string Amount { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string AssuranceType { get; set; }
        public string AssuranceTypeCode { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.AssuranceUsageVO == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AssuranceSerial = responseModel.AssuranceUsageVO.AssuranceSerial,
                Amount = responseModel.AssuranceUsageVO.Amount,
                CurrencySwiftCode = responseModel.AssuranceUsageVO.CurrencySwiftCode,
                AssuranceType = responseModel.AssuranceUsageVO.AssuranceType,
                AssuranceTypeCode = responseModel.AssuranceUsageVO.AssuranceTypeCode
            };
        }
    }
}