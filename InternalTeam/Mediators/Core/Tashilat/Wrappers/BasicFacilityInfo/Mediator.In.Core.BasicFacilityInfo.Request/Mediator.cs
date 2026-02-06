using Mediator.In.Core.BasicFacilityInfo.Request.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Core.BasicFacilityInfo.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.IsPreMediationStep = true;
                bool useInStep = true;
                dispatcherMessage.SetExtraValue("useInStep", useInStep);

                if (!string.IsNullOrWhiteSpace(inputRequestModel.Type))
                {
                    if (!Enum.TryParse(inputRequestModel.Type.ToLower(), out TypeEnum type))
                    {
                        dispatcherMessage.FlowState = false;
                        throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Type" } });
                    }
                    switch (type)
                    {
                        case TypeEnum.loanresources:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetLoanResources");
                            break;
                        case TypeEnum.economicalsection:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetEconomicalSection");
                            break;
                        case TypeEnum.lifeinsurancecompanyinfo:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetLifeInsuranceCompanyInfo");
                            break;
                        case TypeEnum.allconsumptionplacecodes:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetAllConsumptionPlaceCodes");
                            break;
                        case TypeEnum.allexceptioncodes:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetAllExceptionCodes");
                            break;
                        case TypeEnum.allreasontypes:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetAllReasonTypes");
                            break;
                        case TypeEnum.allisiceconomicalsections:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetAllIsicEconomicalSections");
                            break;
                        case TypeEnum.allisiceconomicalbyloantypeandeconomical:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetAllIsicEconomicalSectionsByLoanTypeAndEconomicalSection");
                            break;
                        default:
                            throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Type" } });
                    }
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Type" } });
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}