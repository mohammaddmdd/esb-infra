using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IranNara.InvalidateBlankChequesOfBranch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestModel = requestContent.JsonDeserialize<RequestModel>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                               <list version=""2"">
                                                                   <usecases username= ""{userName}""  password= ""{passWord}"" ip=""{ip}""  currentBranch=""{currentBranch}"">
                                                                       <usecase name=""group-invalidate-blank-cheques-of-branch"">
                                                                           <parameter key=""branchCode"" value=""{requestModel.BranchCode}"" type=""constant""/>
                                                                            <parameter key=""seri"" value=""{string.Join("#", requestModel.ChequeSheet.Select(s => s.Seri).ToList())}"" type=""constant""/>
                                                                            <parameter key=""serial"" value=""{string.Join("#", requestModel.ChequeSheet.Select(s => s.Serial).ToList())}"" type=""constant""/>
                                                                       </usecase>
                                                                   </usecases>
                                                               </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            var result = string.Empty;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                result = ResultModel.Set(message).ToJson();
            }
            else
            {
                GeneralVO serializedResult = null;
                try
                {
                    serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>();
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                }

                var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult?.rsCode);
                result = ResultModel.Set(message).ToJson();
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
