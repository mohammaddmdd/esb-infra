using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Shared.Models
{
    public class InputTest
    {
        public int[] RsCode { get; set; }
        public string RequestBody {  get; set; }
        public object[] ExtraData { get; set; }
        public List<ErrorItem> ErrorLists { get; set; }

        public static InputTest Set(int[] rsCode, string requestBody, object[] extraData = null)
        {
            return new InputTest()
            {
                RsCode = rsCode,
                RequestBody = requestBody,
                ExtraData = extraData
            };
        }

        public static InputTest Set(int[] rsCode, string requestBody, List<ErrorItem> errorLists, object[] extraData = null)
        {
            return new InputTest()
            {
                RsCode = rsCode,
                RequestBody = requestBody,
                ErrorLists= errorLists,
                ExtraData = extraData
            };
        }
    }
}
