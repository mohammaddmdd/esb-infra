using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Net;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators
{
    public class ContextResponseComparator
    {
        public static bool IsSetAsFailed(RequestContext context)
        {
            if (context.Response.StatusCode != (int)HttpStatusCode.Unauthorized)  return false;

            if (context.Response.ContentType != context.Request.ContentType) return false;

            if(!context.Response.Headers.ContainsKey(Constants.Header.ResponseSchema)) return false;

            if (!context.Response.Headers[Constants.Header.ResponseSchema].Equals(Constants.ResponseSchema.Endpoint)) return false;

            var actualResponse = System.Text.Encoding.UTF8.GetString(context.Response.Body);
            var expectedResponse = new EsbResponseBasicModel { IsSuccess = false, RsCode = 815, Message = "خطا در پردازش تراکنش در سيستم بانکي!" };

            return EsbResponseBasicModelComparator.IsEquals(expectedResponse, actualResponse);
        }
    }
}
