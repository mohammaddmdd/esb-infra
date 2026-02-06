using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Models;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Shared;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>(BankCertInfoConsts.BankCertInfoResult)?.JsonDeserialize<InternalRequest>();

                if (inputRequest == null)
                    throw new MediatorException("LastStepResponseNull", (int)RsCodeType.UnknownError);                    
                else                
                    dispatcherMessage.EndPointResponse = inputRequest.IsSuccess
                         ? ResultModel.CreateSuccess(inputRequest.ResultData).ToJson()
                         : ResultModel.CreateUnsuccess(GetCbiRespCode(inputRequest.RsCode), inputRequest.Message).ToJson();
                                   
                dispatcherMessage.ContentType = BankCertInfoConsts.JsonContentType;
            }
            catch(MediatorException exception)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private RespCodeType GetCbiRespCode(int rsCode)
        {
            var respCode = rsCode switch
            {
                (int)RsCodeType.SuccessResult => RespCodeType.OK,
                (int)RsCodeType.NotFoundPaymentCertificatewithThisCertificateCode=> RespCodeType.NotExist,
                (int)RsCodeType.RequiredParameterIsNotEntered => RespCodeType.InvalidCertID,
                _ => RespCodeType.Exception,
            };
            return respCode;
        }

        #endregion
    }
}
