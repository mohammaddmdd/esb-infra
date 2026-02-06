namespace Mediator.In.Cms.UpdateCustomerInfo.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int CustomerType { get; set; }
        public string NationalId { get; set; }
        public string BirthDate { get; set; }
        public string Gender { get; set; }
        public string Mobile { get; set; }
        public string PostalCode { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CustomerNumber = responseModel.CustomerNumber,
                FirstName = responseModel.FirstName,
                LastName = responseModel.LastName,
                CustomerType = responseModel.CustomerType,
                NationalId = responseModel.NationalId,
                BirthDate = responseModel.BirthDate,
                Gender = responseModel.Gender,
                Mobile = responseModel.Mobile,
                PostalCode = responseModel.PostalCode,
                Address = responseModel.Address,
                Email = responseModel.Email
            };
        }
    }
}