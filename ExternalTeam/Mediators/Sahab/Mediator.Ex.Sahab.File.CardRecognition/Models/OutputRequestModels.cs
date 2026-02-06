using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;
using System.Collections.Generic;

namespace Mediator.Ex.Sahab.File.CardRecognition.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, MultipartContent> Create(InputRequest model)
        {
            var output = new Dictionary<string, MultipartContent>()
            {
                {"cardNumber",new MultipartContent{PropType=MultipartPropType.Text,Content=model.CardNumber.ToSafeString().ConvertToBytes()} },
                {"cardCVV2",new MultipartContent{PropType=MultipartPropType.Text,Content=model.CardCVV2.ToSafeString().ConvertToBytes()} },
                {"base64",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Base64.ToSafeString().ConvertToBytes()} },
                {"cardID",new MultipartContent{PropType=MultipartPropType.Text,Content=model.CardID.ToSafeString().ConvertToBytes()} },
                {"cardOwner",new MultipartContent{PropType=MultipartPropType.Text,Content=model.CardOwner.ToSafeString().ConvertToBytes()} },
                {"checksum",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Checksum.ToSafeString().ConvertToBytes()} },
                {"expirationDate",new MultipartContent{PropType=MultipartPropType.Text,Content=model.ExpirationDate.ToSafeString().ConvertToBytes()} },
                {"imagePath",new MultipartContent{PropType=MultipartPropType.Text,Content=model.ImagePath.ToSafeString().ConvertToBytes()} },
                {"location",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Location.ToSafeString().ConvertToBytes()} },
                {"card",new MultipartContent{PropType=MultipartPropType.File,Content=model.Card,FileName=model.FileName} }
            };

            return output;
        }
    }
}
