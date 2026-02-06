namespace Mediator.In.Core.SearchCustomerShahabCodeByCustomerNumber.Models
{
    public class ResultDataModel
    {
        public string NationalCode { get; set; }
        public string Shahab { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                NationalCode = responseModel.SearchCustomer?.NationalCode,
                Shahab = responseModel.SearchCustomer?.Shahab
            };
        }
    }
}