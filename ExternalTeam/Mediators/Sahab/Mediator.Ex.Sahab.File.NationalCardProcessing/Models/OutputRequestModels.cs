using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, MultipartContent> Create(InputRequest model)
        {
            var output = new Dictionary<string, MultipartContent>()
            {
                {"nationalCode",new MultipartContent{PropType=MultipartPropType.Text,Content=model.NationalCode.ToSafeString().ConvertToBytes()} },
                {"name",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Name.ToSafeString().ConvertToBytes()} },
                {"familyName",new MultipartContent{PropType=MultipartPropType.Text,Content=model.FamilyName.ToSafeString().ConvertToBytes()} },
                {"fatherName",new MultipartContent{PropType=MultipartPropType.Text,Content=model.FatherName.ToSafeString().ConvertToBytes()} },
                {"birthday",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Birthday.ToSafeString().ConvertToBytes()} },
                {"expirationDate",new MultipartContent{PropType=MultipartPropType.Text,Content=model.ExpirationDate.ToSafeString().ConvertToBytes()} },
                {"imagePath",new MultipartContent{PropType=MultipartPropType.Text,Content=model.ImagePath.ToSafeString().ConvertToBytes()} },
                {"base64",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Base64.ToSafeString().ConvertToBytes()} },
                {"checksum",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Checksum.ToSafeString().ConvertToBytes()} },
                {"id",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Id.ToSafeString().ConvertToBytes()} },
                {"location",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Face.ToSafeString().ConvertToBytes()} },
                {"face",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Name.ToSafeString().ConvertToBytes()} },
                {"postalCode",new MultipartContent{PropType=MultipartPropType.Text,Content=model.PostalCode.ToSafeString().ConvertToBytes()} },
                {"serial",new MultipartContent{PropType=MultipartPropType.Text,Content=model.Serial.ToSafeString().ConvertToBytes()} },
                {"file",new MultipartContent{PropType=MultipartPropType.File,Content=model.File,FileName=model.FileName} }
            };

            return output;
        }
    }
}
