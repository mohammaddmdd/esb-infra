using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.ChallengeCode.Result.Shares;
using Mediator.Ex.Chakad.ChallengeCode.Result.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.ChallengeCode.Result.Models.SubModels;

//ESBEX-2527
namespace Mediator.Ex.Chakad.ChallengeCode.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var challengeCodeResultBody = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.ChallengeCodeMediatorName}");
                var challengeCodeResult = challengeCodeResultBody.JsonDeserialize<ChallengeCodeResult>();
                if (challengeCodeResult?.ResultData == null)
                    throw new MediatorException("challengeCodeResultIsNull", (int)RsCodeType.InvalidServerResponse);

                if (!challengeCodeResult.IsSuccess || challengeCodeResult.RsCode != (int)RsCodeType.SuccessResult)
                    dispatcherMessage.EndPointResponse = challengeCodeResultBody;
                else
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    var challengeCodeInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.ChallengeCodeMediatorName}").JsonDeserialize<ChallengeCodeInput>();                       
                    
                    var callBackUrlConfig = dispatcherMessage.ApiOptions[MediatorConst.CallbackUrl];                    
                    var chakadActivationCacheModel = GenerateActivationData(dispatcherMessage, inputRequest, challengeCodeInputRequest, challengeCodeResult);
                    var displayData = dispatcherMessage.ApiOptions[MediatorConst.DisplayData];
                    var persianDateTime = PersianDateTimeHelper.Now;
                    var finalDisplayData = string.Format(displayData, inputRequest.CustomerNationalCode, persianDateTime.ToString("yyyy/MM/dd"), persianDateTime.ToString("HH:mm:ss")).Replace("\\n", Environment.NewLine); 
                    var outputRequest = GenerateDigitalSignatureData(inputRequest, challengeCodeInputRequest, challengeCodeResult, chakadActivationCacheModel.ActivationInputRequest, callBackUrlConfig, finalDisplayData);

                    dispatcherMessage.RequestHeaders.Clear();
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.AccessToken, new[] { dispatcherMessage.GetExtraValue<string>(MediatorConst.ActivationAccessToken) });
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.DigitalSignatureMediatorName}", outputRequest.ToSafeJson());
                    dispatcherMessage.SetExtraValue(MediatorConst.ActivationCacheExtraKey, chakadActivationCacheModel.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        private ActivationData GenerateActivationData(DispatcherMessage dispatcherMessage, InputRequest inputRequest, ChallengeCodeInput challengeCodeInputRequest, ChallengeCodeResult challengeCodeResult)
        {
            var activationInputRequest = Activation.Create(inputRequest, challengeCodeInputRequest, challengeCodeResult);
            var headers = new Dictionary<string, string>();
            var chakadHeaders = dispatcherMessage.ApiOptions[MediatorConst.ChakadHeaders].SplitString(",").ToList();
            foreach (var item in chakadHeaders)
            {
                var header = dispatcherMessage.RequestHeaders.Where(x => x.Key == item).FirstOrDefault();
                if (header.Key != null)
                    headers.Add(header.Key, header.Value.FirstOrDefault());
            }
            var activationData = ActivationData.Create(activationInputRequest, headers);
            return activationData;
        }

        private OutputRequest GenerateDigitalSignatureData(InputRequest inputRequest, ChallengeCodeInput challengeCodeInputRequest, ChallengeCodeResult challengeCodeResult, Activation activation, string callBackUrlConfig, string displayData)
        {
            var callbackUrl = string.Format(callBackUrlConfig, inputRequest.RequestId);
            var tbs = GenerateTBS(inputRequest, challengeCodeInputRequest, challengeCodeResult, activation);
            var encodedTbs = Convert.ToBase64String(tbs.ConvertToBytes());
            var outputRequest = OutputRequest.Create(inputRequest, encodedTbs, displayData, callbackUrl);
            return outputRequest;
        }

        private string GenerateTBS(InputRequest inputRequest, ChallengeCodeInput challengeCodeInputRequest, ChallengeCodeResult challengeCodeResult,Activation activation)
        {
            if (inputRequest == null || challengeCodeInputRequest?.Customer == null || challengeCodeResult?.ResultData == null) return null;
            var organization = challengeCodeInputRequest.Organization != null;
            var tbs = $"{challengeCodeResult.ResultData.ChallengeCode}|{inputRequest.TokenType}|{inputRequest.RequestType}|{activation.RequestDateTime}|{challengeCodeInputRequest.Customer.IdCode}|{challengeCodeInputRequest.Customer.IdType}|{challengeCodeInputRequest.Customer.ShahabId}|{(organization ? challengeCodeInputRequest.Organization.IdCode : string.Empty)}|{(organization ? challengeCodeInputRequest.Organization.IdType.ToString() : string.Empty)}|{(organization ? challengeCodeInputRequest.Organization.ShahabId : string.Empty)}";
            return tbs;
        }
    }
}