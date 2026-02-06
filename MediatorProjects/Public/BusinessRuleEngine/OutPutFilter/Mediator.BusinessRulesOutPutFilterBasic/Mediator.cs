using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqModel = dispatcherMessage.Body.JsonDeserialize<RuleEngineOutPutFilterMediatorModel>();
                dispatcherMessage.IsPreMediationStep = true;

                if (reqModel == null || !reqModel.Items.Any())
                {
                    dispatcherMessage.EndPointResponse = dispatcherMessage.RequestResponse.ResponseBody;
                    return;
                }

                var doCheckFactory = RegisterOperatorType(dispatcherMessage, reqModel.Items);

                var deleteItemObjects = new List<object>();
                foreach (var item in reqModel.Items)
                {
                    //if (item.InputSelectorString.Contains(item.ExpectedValues?[0]))
                    //    item.ExpectedValues = new List<string>();
                    doCheckFactory[item.OperatorTypeName.ToLower()]?.DoCheck(item, deleteItemObjects);

                }

                try
                {
                    var deleteItems = deleteItemObjects.Select(x => (DeleteItem)x).ToList();
                    var jsonObject = JsonXmlPathReader.GetJsonByPathSelectorFromJsonOutPutFilter(dispatcherMessage.RequestResponse.ResponseBody, deleteItems, logger);
                    if (jsonObject.IsSuccess)
                        dispatcherMessage.EndPointResponse = jsonObject.Result;
                    else
                        throw new Exception("JsonXmlPathReaderHelper UnSuccess");
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, ex.Message);
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    CreateFailedResponse(dispatcherMessage, reqModel.Common, message);
                }

            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, RuleEngineBasicMediatorModel reqModel, Message message)
        {
            dispatcherMessage.EndPointResponse = new 
            {
                message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ErrorList = new string[] { reqModel.GeneralError}
            }.ToJson();

            dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;

            dispatcherMessage.IsSuccessStatusCode = false;

        }

        private static DoCheckFactory RegisterOperatorType(DispatcherMessage dispatcherMessage, List<RuleEngineOutPutFilterBasicMediatorModel> reqModel)
        {
            var doCheckFactory = new DoCheckFactory();

            var operatorTypes = reqModel.Select(s => s.OperatorTypeName.ToLower()).Distinct().ToList();

            foreach (var item in operatorTypes)
            {
                switch (item)
                {
                    case CheckMethods.DateTimeName:
                        {
                            doCheckFactory.Register(CheckMethods.DateTimeName, () => new DateTimeOperatorType(reqModel.Where(s => s.OperatorTypeName.ToLower() == item).Select(s => s.OperatorName.ToLower()).Distinct().ToList()));
                            break;
                        }
                    case CheckMethods.DoubleName:
                        {
                            doCheckFactory.Register(CheckMethods.DoubleName, () => new DoubleOperatorType(reqModel.Where(s => s.OperatorTypeName.ToLower() == item).Select(s => s.OperatorName.ToLower()).Distinct().ToList()));
                            break;
                        }
                    case CheckMethods.FloatName:
                        {
                            doCheckFactory.Register(CheckMethods.FloatName, () => new FloatOperatorType(reqModel.Where(s => s.OperatorTypeName.ToLower() == item).Select(s => s.OperatorName.ToLower()).Distinct().ToList()));
                            break;
                        }
                    case CheckMethods.IntName:
                        {
                            doCheckFactory.Register(CheckMethods.IntName, () => new IntOperatorType(reqModel.Where(s => s.OperatorTypeName.ToLower() == item).Select(s => s.OperatorName.ToLower()).Distinct().ToList()));
                            break;
                        }
                    case CheckMethods.LongName:
                        {
                            doCheckFactory.Register(CheckMethods.LongName, () => new LongOperatorType(reqModel.Where(s => s.OperatorTypeName.ToLower() == item).Select(s => s.OperatorName.ToLower()).Distinct().ToList()));
                            break;
                        }
                    case CheckMethods.StringName:
                        {
                            doCheckFactory.Register(CheckMethods.StringName, () => new StringOperatorType(reqModel.Where(s => s.OperatorTypeName.ToLower() == item).Select(s => s.OperatorName.ToLower()).Distinct().ToList(),
                                dispatcherMessage.Client.ValidAccounts));
                            break;
                        }
                }
            }
            return doCheckFactory;
        }

    }
}
