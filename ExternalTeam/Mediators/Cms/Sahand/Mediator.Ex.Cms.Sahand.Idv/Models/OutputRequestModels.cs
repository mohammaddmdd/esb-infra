using Mediator.Ex.Cms.Sahand.Idv.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.Idv.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(string serviceName, string userName, string password, InputRequest request, CardInfoInputRequest cardInfo)
        {
            if (request?.PersonInfo is null || cardInfo is null)
                return null;

            return new Dictionary<string, string>
            {
                { "serviceName", serviceName},
                { "userName", userName},
                { "password", password},
                { "trace", request.Trace },
                { "identifier", request.TokenRequestorId },
                { "uniqueReference", request.TokenUniqueReference },
                { "nationalCode", request.PersonInfo.NationalCode.ToString().PadLeft(10,'0') },
                { "firstName", request.PersonInfo?.FirstName ?? string.Empty },
                { "lastName", request.PersonInfo?.LastName ?? string.Empty },
                { "pan", cardInfo.Pan.ToString() },
                { "expireDate", cardInfo.ExpireDate.ToString() },
                { "cvv2", cardInfo.Cvv2.ToSafeString()},
                { "iranianPAR", request.IranianPaymentAccountReference},
            };
        }
    }
}
