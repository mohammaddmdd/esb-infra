using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators
{
    public class EsbResponseBasicModelComparator
    {
        //public static bool IsEquals(string expected, string actual)
        //{
        //    if (string.IsNullOrEmpty(expected) && string.IsNullOrEmpty(actual))
        //        return true;//todo????

        //    var actualResponse = JsonConvert.DeserializeObject<EsbResponseBasicModel>(actual);//(System.Text.Encoding.UTF8.GetString(requestContext.Response.Body));

        //    return IsEquals(actualResponse, actual);

        //}

        public static bool IsEquals(EsbResponseBasicModel expectedResponse, string actual)
        {
            if (expectedResponse == null && string.IsNullOrEmpty(actual))
                return true;//todo????

            var actualResponse = JsonConvert.DeserializeObject<EsbResponseBasicModel>(actual);//(System.Text.Encoding.UTF8.GetString(requestContext.Response.Body));

            if (actualResponse == null || expectedResponse == null)
                return false;

            if (actualResponse.RsCode == expectedResponse.RsCode &&
               actualResponse.IsSuccess == expectedResponse.IsSuccess &&
               actualResponse.Message.Equals(expectedResponse.Message))
                return true;

            return false;
        }
        
    }
}
