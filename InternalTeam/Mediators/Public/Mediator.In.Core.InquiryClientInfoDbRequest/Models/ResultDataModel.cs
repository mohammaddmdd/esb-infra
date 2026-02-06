using Newtonsoft.Json;

namespace Mediator.In.Core.InquiryClientInfoDbRequest.Models
{
    public class ResultDataModel
    {
        public string Name { get; set; }


        public static ResultDataModel Create(List<ResponseModel> responseModel)
        {
            if ((responseModel == null || !responseModel.Any()))
            {
                return null;
            }

            return new ResultDataModel
            {
                Name = responseModel.FirstOrDefault().Name
            };
        }
    }
}