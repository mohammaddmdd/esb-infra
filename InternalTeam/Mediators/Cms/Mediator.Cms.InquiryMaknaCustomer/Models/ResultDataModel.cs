using Newtonsoft.Json;

namespace Mediator.Cms.InquiryMaknaCustomer.Models
{
    public class ResultDataModel
    {
        public static object Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            var serializeObject = JsonConvert.SerializeObject(responseModel.MacnaEstelamCustomerInfoVo, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return JsonConvert.DeserializeObject(serializeObject);
        }
    }
}
