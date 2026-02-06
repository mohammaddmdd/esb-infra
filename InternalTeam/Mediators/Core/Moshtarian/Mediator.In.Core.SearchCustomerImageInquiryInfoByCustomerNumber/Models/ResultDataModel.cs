using Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Shared;
using Newtonsoft.Json;
namespace Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public string LastInquiryDate { get; set; }
        public string CustomerImage { get; set; }
       public static ResultDataModel Set(CustomerImageInquiryInfoVO response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                CustomerNumber = response.CustomerNumber,
                LastInquiryDate = response.LastInquiryDate,
                CustomerImage = response.Base64signature,
            };
        }
    }
}


