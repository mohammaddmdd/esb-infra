
namespace Mediator.In.External.Pichak.InquiryChequeWrapper.Models
{
    public class PichakRequestModel
    {
        public string shahabId { get; set; }
        public string sayadId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        public static PichakRequestModel Set(RequestModel reqModel, CustomerModel customerModel)
        {
            if (reqModel == null || customerModel == null || !customerModel.IsSuccess)
                return null;

            return new PichakRequestModel
            {
                shahabId = customerModel.ResultData.Shahab,
                sayadId = reqModel.SayadId,
                idCode = customerModel.ResultData.NationalCode,
                idType = GetCustomerTypeCode(customerModel.ResultData.CustomerType)
            };
        }

        private static int GetCustomerTypeCode(string customerType)
        {
            switch (customerType.ToLower())
            {
                case "realcustomer":
                    return 1;
                case "legalcustomer":
                    return 2;
                case "foreignrealcustomer":
                    return 3;
                case "foreignlegalcustomer":
                    return 4;
                default:
                    return 0;
            }
        }
    }
}
