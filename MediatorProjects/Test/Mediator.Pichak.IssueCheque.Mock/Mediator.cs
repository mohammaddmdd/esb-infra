using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace Mediator.Pichak.IssueCheque.Mock
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueChequeReq = dispatcherMessage.GetExtraValue<string>("IssueChequeRequest").JsonDeserialize<IssueChequeRequest>();
                var searchChequeRes = dispatcherMessage.GetExtraValue<string>("SearchChequeResponse").JsonDeserialize<SearchChequeResponse>();
                var samCodeWithBranch = dispatcherMessage.GetExtraValue<string>("GetSamCodeWithBranchResponse").JsonDeserialize<SamCodeWithBranchResponse>();
                SearchChequeItem searchChequeItem;

                if (searchChequeRes.IsSuccess)
                {
                    searchChequeItem = searchChequeRes.ResultData?.FirstOrDefault();
                    if (searchChequeItem == null)
                        throw new MediatorException("SearchChequeResponse UnSuccess", 0);
                }
                else
                    throw new MediatorException("SearchChequeResponse UnSuccess", searchChequeRes.RsCode);

                if (samCodeWithBranch.IsSuccess)
                {
                    if (samCodeWithBranch.ResultData == null)
                        throw new MediatorException("SamCodeWithBranchRes UnSuccess", 0);
                }
                else
                    throw new MediatorException("SamCodeWithBranchRes UnSuccess", samCodeWithBranch.RsCode);

                var accountInfoRes = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse").JsonDeserialize<GetAccountInfoResponse>();
                if (!accountInfoRes.IsSuccess)
                    throw new MediatorException("AccInfoRes UnSuccess", accountInfoRes.RsCode);
                if (!accountInfoRes.ResultData.CustomerList.Any() || accountInfoRes.ResultData.CustomerList.Count == 0)
                    throw new MediatorException("No Customer Registers in Account", 2322);

                if (!accountInfoRes.ResultData.CustomerList.Any(a => a.NationalCode == issueChequeReq.IdentificationNumber || a.NationalId == issueChequeReq.IdentificationNumber))
                    throw new MediatorException("AccInfoRes NotFound Customer", 2045);
                if (!issueChequeReq.IdentificationNumbersigners.All(i => accountInfoRes.ResultData.CustomerList.Any(a => a.NationalId == i || a.NationalCode == i)))
                    throw new MediatorException("AccInfoRes NotFound signersCustomer", 2090);
                if (!accountInfoRes.ResultData.CustomerList.Any(a => a.CustomerType == CustomerType.RealCustomer || a.CustomerType == CustomerType.ForeignRealCustomer))
                    throw new MediatorException("AccInfoRes NotFound Any RealCustomer", 2135);

                var pichakReq = PichakRequest.Set(accountInfoRes.ResultData, issueChequeReq, searchChequeItem.OwnerBankCode, samCodeWithBranch.ResultData.SamCode);
                var finalPichakReq = PichakRequest.CalculatRequest(pichakReq).ToSafeJson();

                dispatcherMessage.SecondaryBodyBytes = finalPichakReq.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("PichakBankCode", searchChequeItem.OwnerBankCode);
                dispatcherMessage.SetExtraValue("PichakSayadId", issueChequeReq.SayadId);

                var auth = $"{SystemSettings.RequestManagerOptions.MediatorOptions["PichakUserName"]}:{SystemSettings.RequestManagerOptions.MediatorOptions["PichakPassword"]}";
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };

              var   message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = ResponseMOdel
    .Set(message,
       searchChequeItem.OwnerBankCode,
        issueChequeReq.SayadId,
        "10010013")
    .ToJson();
                dispatcherMessage.ContentType = "application/json";

                dispatcherMessage.IsPreMediationStep = true; 
            }
           

            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
