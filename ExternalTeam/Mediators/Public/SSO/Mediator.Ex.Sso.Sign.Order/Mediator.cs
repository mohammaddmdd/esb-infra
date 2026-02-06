using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sso.Sign.Order.Models;
using Mediator.Ex.Sso.Sign.Order.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Chakad.ChequeIssue.Order.Models;
using Mediator.Ex.Sso.Sign.Order.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2527
namespace Mediator.Ex.Sso.Sign.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string lockKey = string.Empty;

            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var proxyResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.PROXY.SELFCALL");
                var searchCustomerByNumberInputRequest = proxyResponse?.JsonDeserialize<InputSearchCustomerByNumber>();
                if (!searchCustomerByNumberInputRequest.IsSuccess || searchCustomerByNumberInputRequest.RsCode != 1)
                    dispatcherMessage.EndPointResponse = searchCustomerByNumberInputRequest.ToSafeJson();
                else
                {
                    if (searchCustomerByNumberInputRequest?.ResultData == null || !searchCustomerByNumberInputRequest.ResultData.Any())
                        throw new MediatorException("SearchCustomerByNumberResultDataIsNull", 4129);

                    var outputAccountOwners = new List<OutputAccountOwner>();
                    var outputSigners = new List<OutputSigner>();
                    string signerShahabId = null;
                    string signerOrganizationShahabId = null;

                    var mappings = dispatcherMessage.GetExtraValue<Dictionary<string, int>>("Ex-ChequeIssue-InputOutputMappings");
                    var ncList = dispatcherMessage.GetExtraValue<List<string>>("Ex-ChequeIssue-NCSentToCore");
                    var errorList = GenerateNCErrorList(searchCustomerByNumberInputRequest, mappings, ncList);

                    if (!errorList.Any())
                        ConvertCoreResponseToChequeIssueModels(
                            inputRequest,
                            searchCustomerByNumberInputRequest,
                            outputAccountOwners,
                            outputSigners,
                            ref signerShahabId,
                            ref signerOrganizationShahabId);

                    else
                        throw new MediatorException("InvalidNationalCode", 4262, errorList);

                    if (outputAccountOwners == null || !outputAccountOwners.Any())
                        throw new MediatorException("NoCoreResultForAccountOwners", 4129);

                    if (outputSigners == null || !outputSigners.Any())
                        throw new MediatorException("NoCoreResultForSigners", 4129);

                    if (string.IsNullOrWhiteSpace(signerShahabId))
                        throw new MediatorException("NoCoreResultForSignerShahabId", 4129);

                    if (!string.IsNullOrWhiteSpace(inputRequest.SignerOrganizationNationalCode) && string.IsNullOrWhiteSpace(signerOrganizationShahabId))
                        throw new MediatorException("NoCoreResultForSignerOrgShahabId", 4129);

                    var samCode = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.IN.GETSAMCODEWITHBRANCH.RESULT").JsonDeserialize<InputGetSamCodeWithBranch>()?.ResultData?.SamCode;
                    var outputChequeIssueRequest = ChequeIssueOutputRequest.Set(inputRequest, outputAccountOwners, outputSigners, signerShahabId, signerOrganizationShahabId, samCode);
                    var chakadHeaders = dispatcherMessage.ApiOptions["Ex-ChequeIssue-ChakadHeaders"].SplitString(",").ToList();
                    var cachedOutputRequest = CachedOutputRequest.Set(outputChequeIssueRequest, dispatcherMessage.RequestHeaders, chakadHeaders);

                    dispatcherMessage.SetExtraValue("ChakadCacheModel", cachedOutputRequest.ToSafeJson());

                    var chequeIssueInputRequest = cachedOutputRequest.ChequeIssueInputRequest.ToSafeJson();
                    dispatcherMessage.SetExtraValue("ChakadChequeIssueModel", chequeIssueInputRequest);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.CHAKAD.CHEQUEISSUE", chequeIssueInputRequest);

                    var tbs = CreateTBS(inputRequest);
                    var activationAccessToken = dispatcherMessage.GetExtraValue<string>("Ex-ChequeIssue-AccessToken");

                    if (inputRequest.IsPod)
                        CreatePodSsoSignatureRequest(dispatcherMessage, activationAccessToken, tbs);
                    else
                        CreateDigitalSignatureRequest(dispatcherMessage, searchCustomerByNumberInputRequest, inputRequest, tbs, activationAccessToken);

                    dispatcherMessage.IsPreMediationStep = true;
                }

                dispatcherMessage.ContentType = "application/json";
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
            finally
            {
                if (!string.IsNullOrWhiteSpace(lockKey))
                    await cacheService.ReleaseLock(lockKey);
            }
        }

        private static void CreatePodSsoSignatureRequest(DispatcherMessage dispatcherMessage, string activationAccessToken, string tbs)
        {
            var algorithm = CommonHelper.GetConfig(dispatcherMessage, "Ex-ChequeIssue-PodSsoAlgorithm");
            var podSsoOutputRequest = GeneratePodSsoSignatureData(algorithm, activationAccessToken, tbs);
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.SSO.SIGNNAMADBYUSERID", podSsoOutputRequest.ToSafeJson());
        }

        private void CreateDigitalSignatureRequest(DispatcherMessage dispatcherMessage, InputSearchCustomerByNumber searchCustomerByNumberInputRequest, InputRequest inputRequest, string tbs, string activationAccessToken)
        {
            var displayData = CommonHelper.GetConfig(dispatcherMessage, "Ex-ChequeIssue-DisplayData");

            var customerData = new List<string>();

            foreach (var data in searchCustomerByNumberInputRequest.ResultData)
            {
                customerData.Add($"{data.ResultData.FirstName} {data.ResultData.LastName} : {data.ResultData.NationalCode} ");
            }

            var persianDateTime = PersianDateTimeHelper.Now;
            var finalDisplayData = string.Format(displayData, inputRequest.SeriesNo + "/" + inputRequest.SerialNo, inputRequest.SayadId,
                inputRequest.Amount.ToString("#,0"), string.Join("/", customerData), inputRequest.DueDate.CheckPersianDateReturnByFormat(),
                persianDateTime.ToString("yyyy/MM/dd"), persianDateTime.ToString("HH:mm:ss")).Replace("\\n", Environment.NewLine);

            var callBackUrlConfig = CommonHelper.GetConfig(dispatcherMessage, "Ex-ChequeIssue-CallBackUrl");

            var digitalSignatureOutputRequest = GenerateDigitalSignatureData(inputRequest, callBackUrlConfig, finalDisplayData, tbs);

            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST", digitalSignatureOutputRequest.ToSafeJson());
            dispatcherMessage.RequestHeaders.Add("accessToken", new[] { activationAccessToken });
        }

        #region PRIVATE METHODS

        private List<ErrorItemWithValue> GenerateNCErrorList(InputSearchCustomerByNumber bodyRequest, Dictionary<string, int> mappings, List<string> ncList)
        {
            var errorList = new List<ErrorItemWithValue>();

            for (int i = 0; i < bodyRequest.ResultData.Count; i++)
            {
                var result = bodyRequest.ResultData[i];

                if (!result.IsSuccess || result.RsCode != 1 || result.ResultData == null)
                {
                    foreach (var map in mappings)
                    {
                        if (map.Value == i)
                        {
                            errorList.Add(new ErrorItemWithValue()
                            {
                                Code = 1038,
                                ParamName = map.Key,
                                ParamPath = map.Key,
                                Values = new List<object> { ncList[i] }
                            });
                        }
                    }
                }
            }

            return errorList;
        }

        private static void ConvertCoreResponseToChequeIssueModels(InputRequest inputRequest, InputSearchCustomerByNumber bodyRequest, List<OutputAccountOwner> outputAccountOwners, List<OutputSigner> outputSigners, ref string signerShahabId, ref string signerOrganizationShahabId)
        {
            foreach (var result in bodyRequest.ResultData)
            {
                var isShahabEmpty = string.IsNullOrWhiteSpace(result.ResultData.Shahab);
                var isNationalCodeEmpty = string.IsNullOrWhiteSpace(result.ResultData.NationalCode);
                var isCustomerTypeEmpty = string.IsNullOrWhiteSpace(result.ResultData.CustomerType);
                var isFirstNameEmpty = string.IsNullOrWhiteSpace(result.ResultData.FirstName);
                var isLastNameEmpty = string.IsNullOrWhiteSpace(result.ResultData.LastName);

                if (!isShahabEmpty && !isNationalCodeEmpty && !isCustomerTypeEmpty && !isFirstNameEmpty && !isLastNameEmpty)
                {
                    foreach (var accOwnerNC in inputRequest.AccountOwnersNationalCode)
                    {
                        if (result.ResultData.NationalCode == accOwnerNC)
                            outputAccountOwners.Add(OutputAccountOwner.Set(result.ResultData));
                    }

                    foreach (var signerNC in inputRequest.SignersNationalCodelist)
                    {
                        OutputChequeSigner outputChequeSigner = null;
                        OutputSignGrantor outputSignGrantor = null;
                        OutputSigner outputSigner;

                        if (result.ResultData.NationalCode == signerNC.SignerNationalCode)
                            outputChequeSigner = OutputChequeSigner.Set(result.ResultData);

                        if (result.ResultData.NationalCode == signerNC.SignGrantorNationalCode)
                            outputSignGrantor = OutputSignGrantor.Set(result.ResultData);

                        if (outputChequeSigner != null || outputSignGrantor != null)
                        {
                            outputSigner = OutputSigner.Set(signerNC, outputChequeSigner, outputSignGrantor);
                            outputSigners.Add(outputSigner);
                        }
                    }

                    if (inputRequest.SignerNationalCode == result.ResultData.NationalCode)
                        signerShahabId = result.ResultData.Shahab;

                    if (inputRequest.SignerOrganizationNationalCode == result.ResultData.NationalCode)
                        signerOrganizationShahabId = result.ResultData.Shahab;
                }
                else
                {
                    var param = CreateParamErrorsLog(isShahabEmpty, isNationalCodeEmpty, isCustomerTypeEmpty, isFirstNameEmpty, isLastNameEmpty);
                    throw new MediatorException($"EmptyOrNullParams:{param} FromCoreResponse", 4129);
                }
            }
        }

        private static string CreateTBS(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return string.Join("|", inputRequest.SayadId, inputRequest.DueDate, inputRequest.Amount,
                                Convert.ToBase64String(inputRequest.Description.ConvertToBytes()),
                                SortAndConcat(inputRequest.Receivers),
                                !string.IsNullOrWhiteSpace(inputRequest.ToIban) ? inputRequest.ToIban : string.Empty,
                                !string.IsNullOrWhiteSpace(inputRequest.Reason) ? inputRequest.Reason : string.Empty);
        }

        private static string SortAndConcat(List<InputReceiver> receivers)
        {
            var sortedReceivers = receivers.Select(s => s).OrderBy(s => s.IdCode.ToSafeLong()).ToList();

            var list = new List<string>();

            foreach (var item in sortedReceivers)
            {
                list.Add(string.Join("_", item.IdCode, item.IdType, item?.ShahabId));
            }

            return string.Join("|", list);
        }

        private static string CreateParamErrorsLog(bool isShahabEmpty, bool isNationalCodeEmpty, bool isCustomerTypeEmpty, bool isFirstNameEmpty, bool isLastNameEmpty)
        {
            var paramList = new List<string>();

            if (isShahabEmpty)
                paramList.Add("Shahab");
            if (isNationalCodeEmpty)
                paramList.Add("NationalCode");
            if (isCustomerTypeEmpty)
                paramList.Add("CustomerType");
            if (isFirstNameEmpty)
                paramList.Add("FirstName");
            if (isLastNameEmpty)
                paramList.Add("LastName");

            return string.Join(',', paramList);
        }

        private static DigitalSignatureOutputRequest GenerateDigitalSignatureData(InputRequest inputRequest, string callBackUrlConfig, string displayData, string tbs)
        {
            var encodedTbs = Convert.ToBase64String(tbs.ConvertToBytes());
            var callbackUrl = string.Format(callBackUrlConfig, inputRequest.RequestId);
            var digitalSignatureOutputRequest = DigitalSignatureOutputRequest.Set(inputRequest, callbackUrl, displayData, encodedTbs);
            return digitalSignatureOutputRequest;
        }

        private static PodSsoSignatureOutputRequest GeneratePodSsoSignatureData(string algorithm, string accessToken, string tbs)
        {
            var encodedTbs = Convert.ToBase64String(tbs.ConvertToBytes());
            var podSsoSignatureOutputRequest = PodSsoSignatureOutputRequest.Set(algorithm, accessToken, encodedTbs);

            return podSsoSignatureOutputRequest;
        }

        #endregion
    }
}