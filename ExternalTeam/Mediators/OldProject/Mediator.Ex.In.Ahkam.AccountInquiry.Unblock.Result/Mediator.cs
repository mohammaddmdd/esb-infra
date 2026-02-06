using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result.Enums;
using Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result.Models;
using Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result.Helpers;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accountInfoResponse = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                if (string.IsNullOrEmpty(accountInfoResponse))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);

                var inquiryResult = accountInfoResponse?.JsonDeserialize<EsbResult>();
                await CheckInquiryResult(dispatcherMessage, requestManager, inquiryResult);

                var request = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                var requestItem = request.JsonDeserialize<InputRequest>();
                await CheckIsPersonTypeMatchWithAccountOwnershipType(requestManager, inquiryResult.ResultData?.AccountOwnershipType?.Code, requestItem.PersonType.Value);

                var accountStatusCode = dispatcherMessage.GetExtraValue<string>("AccountStatusCode");
                if (!string.IsNullOrEmpty(accountStatusCode))
                {
                    if (accountStatusCode == "9")
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 13);
                }

                var isRial = dispatcherMessage.GetExtraValue<bool>("IsRial");
                if (!isRial)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 12);

                var (isSuccess, rsCode) = IsValidInquiry(inquiryResult, requestItem);
                if (!isSuccess)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", rsCode);

                if (!requestItem.IsReal)
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.EndPointResponse = string.Empty;
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count - 1;
                    return;
                }

                var depositNumber = inquiryResult?.ResultData.AccountNum;
                var outputRequest = OutputRequest.Create(requestItem, depositNumber);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.IN.AHKAM.SEARCHBLOCKANDUNBLOCK.UNBLOCK.RESULT", outputRequest.ToSafeJson());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
        }

        #region Private Methods

        private async Task CheckInquiryResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, EsbResult inquiryResult)
        {
            if (!inquiryResult.IsSuccess)
            {
                var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
                if (isSepahBank && (inquiryResult.RsCode == 1079 || inquiryResult.RsCode == 1128))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                if (inquiryResult.RsCode == 1128)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 4);
                else
                    throw new MediatorException(inquiryResult.Message, 0);
            }
            else
            {
                var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Ex.Sepah.GetSepahArziAccount");
                if (index != -1)
                    dispatcherMessage.MediatorNamespaces.RemoveAt(index);
            }
        }
        private async Task CheckIsPersonTypeMatchWithAccountOwnershipType(IRequestManager requestManager, int? accountOwnershipType, int personType)
        {
            var isMatch = accountOwnershipType != null && accountOwnershipType == personType;
            if (!isMatch)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", 19);
        }
        private (bool isSuccess, int rsCode) IsValidInquiry(EsbResult inquiryResult, InputRequest inputRequest)
        {

            if (string.IsNullOrEmpty(inputRequest.PersonCode) || inputRequest.PersonCode.Any(char.IsLetter) || (inputRequest.PersonCode.Length != 10 && inputRequest.PersonType == (int)PersonType.RealPerson)
               || (inputRequest.PersonCode.Length != 11 && inputRequest.PersonType == (int)PersonType.LegalPerson)
               || (inputRequest.PersonCode.Length != 13 && inputRequest.PersonType == (int)PersonType.ForeignPerson)
               || (inputRequest.PersonCode.Length != 13 && inputRequest.PersonType == (int)PersonType.ForeignLegalPerson))
            {
                return (false, 6);
            }
            switch (inputRequest.PersonType)
            {
                case 1:
                    return (inquiryResult.ResultData.CustomerList.Any(c => c.CustomerType == CustomerType.RealCustomer && c.NationalCode == inputRequest.PersonCode), 7);
                case 2:
                    return (inquiryResult.ResultData.CustomerList.Any(c => c.CustomerType == CustomerType.LegalCustomer && c.NationalId == inputRequest.PersonCode && (string.IsNullOrEmpty(c.State) || c.State == "فعال" || c.State == "معتبر" || c.State == "1")), 7);
                case 3:
                case 4:
                    var personCode = inputRequest.PersonCode.ToSafeLong();
                    return (inquiryResult.ResultData.CustomerList.Any(c => (c.CustomerType == CustomerType.ForeignRealCustomer && (c.IdentificationNumber.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode)) ||
                    (c.CustomerType == CustomerType.ForeignLegalCustomer && (string.IsNullOrEmpty(c.State) || c.State == "فعال" || c.State == "معتبر" || c.State == "1") && (c.IdentificationNumber.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode))), 7);
                default:
                    return (false, 6);
            }
        }

        #endregion
    }
}



