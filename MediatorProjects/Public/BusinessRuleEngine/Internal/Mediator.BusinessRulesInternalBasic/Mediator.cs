using Microsoft.Extensions.Logging;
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

namespace Mediator.BusinessRulesInternalBasic
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqModel = dispatcherMessage.Body.JsonDeserialize<RuleEngineInternalMediatorModel>();
                dispatcherMessage.IsPreMediationStep = true;

                if (reqModel == null || !reqModel.Items.Any())
                    return;

                var doCheckFactory = RegisterOperatorType(dispatcherMessage, reqModel.Items);

                var errorItem = new List<object>();

                foreach (var item in reqModel.Items)
                    doCheckFactory[item.OperatorTypeName.ToLower()]?.DoCheck(item, errorItem);


                if (errorItem.Count > 0)
                {
                    dispatcherMessage.StatusCode = errorItem.Count == 1 ? (HttpStatusCode)reqModel.Items[0].ErrorStatusCode : (HttpStatusCode)reqModel.Common.ErrorStatusCode;
                    var message = await requestManager.GetResultMessageByRsCode(1038);

                    dispatcherMessage.EndPointResponse =
                    new
                    {
                        message.RsCode,
                        Message = message.FaMessage,
                        IsSuccess = false,
                        ErrorList = errorItem
                    }.ToJson();

                    dispatcherMessage.IsSuccessStatusCode = false;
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

        private static DoCheckFactory RegisterOperatorType(DispatcherMessage dispatcherMessage, List<RuleEngineInternalBasicMediatorModel> reqModel)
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
