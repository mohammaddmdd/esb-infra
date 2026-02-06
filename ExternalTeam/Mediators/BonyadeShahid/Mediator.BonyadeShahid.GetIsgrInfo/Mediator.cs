using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using Polly;
using System.Text;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums; 

namespace Mediator.BonyadeShahid.GetIsgrInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["GsbServiceAuthUserName"];
            var password = mediatorOptions["GsbServiceAuthPassword"];

            var bonyadeShahid_username = mediatorOptions["BonyadeShahid_UserName"];
            var bonyadeShahid_password = mediatorOptions["BonyadeShahid_Password"];

            var auth = $"{username}:{password}";
            var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "Authorization"))
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { authHeader };
            else
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });


            if ((requestItem.NationalCode.Length != 10) ||
                (!double.TryParse(requestItem.NationalCode, out double _nationalCode)))
                throw new MediatorException("Invalid input data.", 1038);


            dispatcherMessage.SecondaryBodyBytes =
               $@"<Envelope xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <Body>
                        <GetIsgrInfo xmlns=""http://tempuri.org/"">
                            <!-- Optional -->
                            <request>
                                <Password xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.Infrastructure.Base.Contracts.Data"">{bonyadeShahid_password}</Password>
                                <UserName xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.Infrastructure.Base.Contracts.Data"">{bonyadeShahid_username}</UserName>
                                <NationalCode xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.Infrastructure.Base.Contracts.Data"">{requestItem.NationalCode}</NationalCode>
                            </request>
                        </GetIsgrInfo>
                    </Body>
                </Envelope>".ConvertToBytes();

            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            dispatcherMessage.HttpMethod = HttpMethodType.Post; 
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            string result;
            ServiceBus.ApiGateway.Core.Business.Models.Message message;
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                var model = await endPointResponse.XmlDeserialize<Envelope>();

                if (model.Body.GetIsgrInfoResponse.GetIsgrInfoResult.IsError.Text == "false")
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    result = SetSuccessfulResult(message.FaMessage, message.RsCode, model.Body.GetIsgrInfoResponse.GetIsgrInfoResult);
                }
                else
                {
                   
                    switch (model.Body.GetIsgrInfoResponse.GetIsgrInfoResult.ErrorCode.Text)
                    {
                        case "3":
                            message = await requestManager.GetResultMessageByRsCode(1985); 
                            break;
                        case "1":
                            message = await requestManager.GetResultMessageByRsCode(1676);
                            break;
                        default:
                            message = await requestManager.GetResultMessageByRsCode(0);
                            break;
                    }
                    result = SetUnsuccessfulResult(message.FaMessage, message.RsCode);
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);

            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetSuccessfulResult(string message, int rsCode, GetIsgrInfoResult item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = new
                {
                    item.ApplicantId,
                    item.CaptivityDurationDays,
                    item.FirstName,
                    item.LastName,
                    item.IsAsr,
                    item.IsAsrChild,
                    item.IsAsrParent,
                    item.IsAsrSibling,
                    item.IsAsrSpouse,
                    item.IsAzd,
                    item.IsAzdChild,
                    item.IsAzdSpouse,
                    item.IsJbz,
                    item.IsJbzChild,
                    item.IsJbzSpouse,
                    item.IsMfq,
                    item.IsMfqChild,
                    item.IsMfqParent,
                    item.IsMfqSibling,
                    item.IsMfqSpouse,
                    item.IsShd,
                    item.IsShdChild,
                    item.IsShdParent,
                    item.IsShdRelated,
                    item.IsShdSibling,
                    item.IsShdSpouse,
                    item.JbzPercent,
                    item.ParentCaptivityDurationDays,
                    item.ParentJbzPercent,
                    item.SpouseCaptivityDurationDays,
                    item.SpouseJbzPercent,
                }
            }.ToJson();
        }
        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }

    }

}
