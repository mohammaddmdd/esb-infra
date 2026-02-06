using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, MultipartContent> Create(InputRequest model)
        {
            var output = new Dictionary<string, MultipartContent>()
            {
                {"tbc",new MultipartContent{PropType = MultipartPropType.Text , Content = model.Tbc.ToSafeString().ConvertToBytes()} },
                {"file",new MultipartContent{PropType = MultipartPropType.File , Content = model.File , FileName = model.FileName} },
            };

            return output;
        }
    }
}
