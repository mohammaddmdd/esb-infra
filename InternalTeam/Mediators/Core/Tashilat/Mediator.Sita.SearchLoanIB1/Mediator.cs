using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Sita.SearchLoanIB1
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContent.JsonDeserialize<SearchLoanIB1Request>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];           
            var sitaStatusId = mediatorOptions["SitaStatusId"];
            var loanTypeCode = mediatorOptions["SitaLoanTypes"];

            var sendingXml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""search-loan-ib-1"" pattern=""search-loan-ib-1.txt"">
                        <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}""/>
                        <parameter key=""fileNumber"" value=""{requestItem.FileNumber}""/>
                        <parameter key=""statusId"" value=""{sitaStatusId}""/>
                        <parameter key=""branchGroupCode"" value=""ALL_BRANCHES_BRANCH_GROUP"" />
                        <parameter key=""firstIndex"" value=""{requestItem.FirstIndex}"" type=""constant""/> 
                        <parameter key=""maxCount"" value=""{requestItem.MaxCount}"" type=""constant""/>
                        <parameter key=""loanTypeCode"" value=""{loanTypeCode}""/> 
                        </usecase>
                        </usecases>
                        </list>";

            dispatcherMessage.X_Www_Form_Urlencoded_Content = sendingXml;
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;

            dynamic serializedResult = null;

            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

            var resultResponse = string.Empty;
            Message resultMessage;
            switch (serializedResult)
            {
                case ResponseModel result:
                    if (result.SearchLoanFileVO?.Count > 0)
                        resultMessage = await requestManager.GetThirdPartyResultMessages("Core", result.SearchLoanFileVO?.FirstOrDefault()?.RsCode);
                    else
                        resultMessage = await requestManager.GetThirdPartyResultMessages("Core", "LO_01");

                    resultResponse = TemplateResult(resultMessage, result);
    
                    break;
                case GeneralVO result:
                    resultMessage = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);

                    resultResponse = new
                    {
                        IsSuccess = false,
                        Message = result.errorMessage,
                        resultMessage.RsCode,
                        ResultData = result
                    }.ToJson();
                    break;
            }
            dispatcherMessage.EndPointResponse = resultResponse;
            dispatcherMessage.ContentType = "application/json";
        }
        private string TemplateResult(Message message, ResponseModel model = null)
        {
            List<IResultModel> obj = null;
            if (model != null)
                obj = model.SearchLoanFileVO.Select(SuccessResultModel.Set).ToList<IResultModel>();
            return ResultModel.Set(message, obj).ToJson();
        }
    }
}
