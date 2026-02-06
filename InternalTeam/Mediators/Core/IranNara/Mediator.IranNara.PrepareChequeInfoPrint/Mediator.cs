using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.IranNara.PrepareChequeInfoPrint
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
                                                                       <usecase name=""prepare-chequebook-info-for-print"">
                                                                           <parameter key=""branchCode"" value=""{requestModel.BranchCode}"" type=""constant""/>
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
                result = TemplateResult(message);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel)
                {
                    var castModel = (serializedResult as ResponseModel);
                    var rsCode = castModel?.RsCode;
                    var message= !string.IsNullOrWhiteSpace(rsCode)? await requestManager.GetThirdPartyResultMessages("Core", rsCode) : await requestManager.GetResultMessageByRsCode(0);
                    message.FaMessage = message.RsCode != 1 ? !string.IsNullOrEmpty(castModel.ErrorMessage) ? castModel.ErrorMessage : message.FaMessage : message.FaMessage;

                    result = message.RsCode==1 ? TemplateResult(message, castModel) : TemplateResult(message);                    
                }
                else
                {
                    var castModel = (serializedResult as GeneralVO);
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.rsCode);
                    result = TemplateResult(message);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";

        }

        private string TemplateResult(Message message, ResponseModel model = null)
        {
            IEnumerable<IResultModel> myList = null;
            if (model != null)
                myList = model?.ChequeBookInfoList?.ChequeBookInfo?.Select(s => SuccessResultModel.Set(s, model.TransactionCode)).ToList<IResultModel>();
            return ResultModel.Set(message, myList).ToJson();
        }
    }
}
