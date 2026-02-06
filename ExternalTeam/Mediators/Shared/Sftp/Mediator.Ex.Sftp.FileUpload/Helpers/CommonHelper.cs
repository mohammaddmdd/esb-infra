using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Sftp.FileUpload.Helpers
{
    public class CommonHelper
    {
        public static ErrorItemWithValue GetErrorItem(int rsCodeType, string propertyName, object propertyValue)
        {
            return new ErrorItemWithValue
            {
                Code = rsCodeType,
                ParamName = propertyName,
                ParamPath = propertyName,
                Values = new List<object> { propertyValue }
            };
        }

        public static string GenerateFileNames(string fileName,Dictionary<string,byte[]> attachments)
        {
            string fileNames = "";
            if (!string.IsNullOrEmpty(fileName))
                fileNames = fileName;
            else
                foreach (var item in attachments)
                    fileNames += $"{item.Key},";

            return fileNames.Trim(',');
        }
    }
}
