using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.Ahkam.AccountInquiry.Result.Shared;
using Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.In.Ahkam.AccountInquiry.Result.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ESBResult = Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models.Result;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inquiryResult = dispatcherMessage.GetExtraValue<string>($"{AccountInquiryEndConsts.Response}-{AccountInquiryEndConsts.InquiryResultMediatorName}");                
                if (string.IsNullOrWhiteSpace(inquiryResult))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.ErrorInProcessingBankTransaction, (int)RsCodeType.UnknownError);

                var internalAccountInquiry = inquiryResult?.JsonDeserialize<InternalAccountInquiryResponse>();
                var result = GenerateGetAccountInfoResponse(internalAccountInquiry);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = AccountInquiryEndConsts.JsonContentType;
                dispatcherMessage.SetExtraValue($"{AccountInquiryEndConsts.Request}-{AccountInquiryEndConsts.CalculateResultMediator}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.ErrorInProcessingBankTransaction, (int)RsCodeType.UnknownError);
            }
        }
        #region PRIVATE METHODS

        private ESBResult GenerateGetAccountInfoResponse(InternalAccountInquiryResponse internalAccountInquiry)
        {
            ESBResult internalResult;
            var people = GetPersonResult(internalAccountInquiry.Persons);
            internalResult = SuccessResult.Create(internalAccountInquiry, people);
            return internalResult;
        }

        private List<PersonResult> GetPersonResult(List<InternalPerson> people)
        {
            if (people == null || !people.Any())
                return null;
            var result = new List<PersonResult>();
            for (int i = 0; i < people.Count; i++)
            {
                var person = PersonResult.Create(people[i]);
                if (person != null) result.Add(person);
            }
            return result;
        }

        #endregion
    }
}