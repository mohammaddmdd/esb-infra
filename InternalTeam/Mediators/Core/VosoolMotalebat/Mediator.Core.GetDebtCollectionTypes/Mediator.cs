using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Core.GetDebtCollectionTypes
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage);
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
            var deserializedResult = await GetCoreResponse(dispatcherMessage);

            if (deserializedResult is DCTypeDataListDTO dCTypeDataListDTO)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", dCTypeDataListDTO.RsCode);
                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.RsCode, message.FaMessage, dCTypeDataListDTO.DcTypeServiceDTOList.DCTypeServiceDTO);
                else
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.RsCode, dCTypeDataListDTO.ErrorMessage);
            }
            else
            {
                var generalModel = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.RsCode, generalModel.errorMessage);
            }

            dispatcherMessage.ContentType = "application/json";
        }

        #region Private Methods

        private async Task<dynamic> GetCoreResponse(DispatcherMessage dispatcherMessage)
        {
            dynamic deserializedResult = null;

            return await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DCTypeDataListDTO>());
        }

        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                      <list>
                          <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                              <usecase usePattern=""true"" pattern=""/get-debt-collection-types-for-create-dc-file.txt"" subsystem=""debtcollection"" name="""">
                              <request no=""1""> </request>
                              </usecase>
                              </usecases>
                      </list>";
        }

        #endregion

    }
}
