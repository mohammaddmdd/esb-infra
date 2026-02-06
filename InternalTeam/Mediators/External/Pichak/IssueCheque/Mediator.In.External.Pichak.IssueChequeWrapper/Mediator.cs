using Mediator.In.External.Pichak.IssueChequeWrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.External.Pichak.IssueChequeWrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueChequeReq = dispatcherMessage.GetExtraValue<string>(PichakConst.IssueChequeRequest)?.JsonDeserialize<IssueChequeRequest>();
                var searchChequeRes = dispatcherMessage.GetExtraValue<string>(PichakConst.SearchChequeResponse)?.JsonDeserialize<SearchChequeResponse>();
                var samCodeWithBranch = dispatcherMessage.GetExtraValue<string>(PichakConst.GetSamCodeWithBranchResponse)?.JsonDeserialize<SamCodeWithBranchResponse>();

                SearchChequeItem searchChequeItem;

                if (searchChequeRes.IsSuccess)
                {
                    searchChequeItem = searchChequeRes.ResultData?.FirstOrDefault();
                    if (searchChequeItem == null)
                        throw new MediatorException("SearchChequeRes UnSuccess", 0);
                }
                else
                    throw new MediatorException("SearchChequeRes UnSuccess", searchChequeRes.RsCode);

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

                if ((issueChequeReq.AccountOwners == null || !issueChequeReq.AccountOwners.Any()) && !accountInfoRes.ResultData.CustomerList.Any(a => a.NationalCode == issueChequeReq.IdentificationNumber || a.NationalId == issueChequeReq.IdentificationNumber))
                    throw new MediatorException("AccInfoRes NotFound Customer", 2045);

                if ((issueChequeReq.Signers == null || !issueChequeReq.Signers.Any()) && (issueChequeReq.IdentificationNumbersigners != null && issueChequeReq.IdentificationNumbersigners.Any()) && !issueChequeReq.IdentificationNumbersigners
                    .All(i => accountInfoRes.ResultData.CustomerList.Any(a => (a.NationalId != null && a.NationalId == i) || (a.NationalCode != null && a.NationalCode == i))))
                    throw new MediatorException("AccInfoRes NotFound signersCustomer", 2090);
                if (!accountInfoRes.ResultData.CustomerList.Any(a => a.CustomerType == CustomerType.RealCustomer || a.CustomerType == CustomerType.ForeignRealCustomer))
                    throw new MediatorException("AccInfoRes NotFound Any RealCustomer", 2135);

                var oldIban = dispatcherMessage.GetExtraValue<string>("OldIban");
                if (!string.IsNullOrEmpty(oldIban))
                    accountInfoRes.ResultData.Iban = oldIban;

                var pichakReq = PichakRequest.Set(accountInfoRes.ResultData, issueChequeReq, searchChequeItem.OwnerBankCode, samCodeWithBranch.ResultData.SamCode, dispatcherMessage);
                var finalPichakReq = PichakRequest.CalculatRequest(pichakReq).ToSafeJson();


                dispatcherMessage.SetExtraValue("PichakBankCode", searchChequeItem.OwnerBankCode);
                dispatcherMessage.SetExtraValue("PichakSayadId", issueChequeReq.SayadId);

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.PICHAK.ISSUECHEQUE", finalPichakReq);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

    }
}
