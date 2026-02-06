using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.ChequeIssue.Calculator.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Chakad.ChequeIssue.Calculator.Helpers;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels;

//ESBEX-2527
namespace Mediator.Ex.Chakad.ChequeIssue.Calculator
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

                    var userRequestId = dispatcherMessage.GetExtraValue<string>("ModernRequestId");

                    var outputChequeIssueRequest = ChequeIssueOutputRequest.Set(inputRequest, outputAccountOwners, outputSigners, signerShahabId, signerOrganizationShahabId, samCode, userRequestId);
                    var chakadHeaders = dispatcherMessage.ApiOptions["Ex-ChequeIssue-ChakadHeaders"].SplitString(",").ToList();
                    var cachedOutputRequest = CachedOutputRequest.Set(outputChequeIssueRequest, dispatcherMessage.RequestHeaders, chakadHeaders);

                    dispatcherMessage.SetExtraValue("ChakadCacheModel", cachedOutputRequest.ToSafeJson());
                    dispatcherMessage.SetExtraValue("SignersNationalCodelist", inputRequest.SignersNationalCodelist.ToSafeJson());

                    var chequeIssueInputRequest = cachedOutputRequest.ChequeIssueInputRequest.ToSafeJson();
                    dispatcherMessage.SetExtraValue("ChequeIssueInputRequest", chequeIssueInputRequest);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.CHAKAD.CHEQUEISSUE", chequeIssueInputRequest);
                    bool isSendingPaymentId = false;

                    var sendPaymentId = CommonHelper.GetConfig(dispatcherMessage, "Ex-ChequeIssue-SendPaymentId");
                    if(!string.IsNullOrWhiteSpace(sendPaymentId) && sendPaymentId.ToSafeBool())
                        isSendingPaymentId = true;
                    var tbs = CreateTBS(inputRequest , isSendingPaymentId);
                    logger.LogInformation($"TBS is : {tbs}");
                    var activationAccessToken = dispatcherMessage.GetExtraValue<string>("Ex-ChequeIssue-AccessToken");

                    //For ChequeIssueSync
                    //if (inputRequest.IsPod)
                    //    CreatePodSsoSignatureRequest(dispatcherMessage, activationAccessToken, tbs);
                    //else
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
                if (data.ResultData.CustomerType.Equals("LegalCustomer", StringComparison.OrdinalIgnoreCase))
                    customerData.Add($"{data.ResultData.Name} : {data.ResultData.NationalCode} ");
                else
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

                bool isNameValid = false;
                bool isLegalCustomer = false;
                if (!isCustomerTypeEmpty)
                {
                    isLegalCustomer = result.ResultData.CustomerType.Equals("LegalCustomer", StringComparison.OrdinalIgnoreCase);
                    isNameValid = NameValidation(isLegalCustomer, result.ResultData);
                }
                if (!isShahabEmpty && !isNationalCodeEmpty && !isCustomerTypeEmpty && isNameValid)
                {
                    foreach (var accOwnerNC in inputRequest.AccountOwnersNationalCode)
                    {
                        if (result.ResultData.NationalCode == accOwnerNC)
                        {
                            outputAccountOwners.Add(
                                isLegalCustomer
                                ? OutputAccountOwner.SetLegalPerson(result.ResultData)
                                : OutputAccountOwner.SetRealPerson(result.ResultData));
                        }
                    }

                    foreach (var signerNC in inputRequest.SignersNationalCodelist)
                    {
                        OutputChequeSigner outputChequeSigner = null;
                        OutputSignGrantor outputSignGrantor = null;
                        OutputSigner outputSigner;

                        if (result.ResultData.NationalCode == signerNC.SignerNationalCode)
                        {
                            outputChequeSigner = isLegalCustomer
                                ? OutputChequeSigner.SetLegalCustomer(result.ResultData)
                                : OutputChequeSigner.SetRealCustomer(result.ResultData);
                        }

                        if (result.ResultData.NationalCode == signerNC.SignGrantorNationalCode)
                        {
                            outputSignGrantor = isLegalCustomer
                                ? OutputSignGrantor.SetLegalCustomer(result.ResultData)
                                : outputSignGrantor = OutputSignGrantor.SetRealCustomer(result.ResultData);
                        }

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
                    var param = CreateParamErrorsLog(isShahabEmpty, isNationalCodeEmpty, isCustomerTypeEmpty, isNameValid);
                    throw new MediatorException($"EmptyOrNullParams:{param} FromCoreResponse", 4129);
                }
            }
        }

        public static bool NameValidation(bool isLegalCustomer, SearchCustomerByNumberResultData result)
        {
            if (isLegalCustomer)
                return !string.IsNullOrWhiteSpace(result.Name);

            return
                !string.IsNullOrWhiteSpace(result.FirstName) &&
                !string.IsNullOrWhiteSpace(result.LastName);
        }

        public static bool IsNameValid(SearchCustomerByNumberResultData result) =>
        (
            !string.IsNullOrWhiteSpace(result.FirstName) &&
            !string.IsNullOrWhiteSpace(result.LastName)
        )
        ||
        string.IsNullOrWhiteSpace(result.Name);

        private static string CreateTBS(InputRequest inputRequest,bool sendingPayment)
        {
            if (inputRequest == null)
                return null;

            var parts = new List<string>
            {
                inputRequest.SayadId,
                inputRequest.DueDate,
                inputRequest.Amount.ToString(),
                Convert.ToBase64String(inputRequest.Description.ConvertToBytes()),
                SortAndConcat(inputRequest.Receivers),
                string.IsNullOrWhiteSpace(inputRequest.ToIban) ? string.Empty : inputRequest.ToIban,
                string.IsNullOrWhiteSpace(inputRequest.Reason) ? string.Empty : inputRequest.Reason
            };

            if (sendingPayment)
                parts.Add(inputRequest.PaymentId);

            return string.Join("|", parts);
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

        private static string CreateParamErrorsLog(bool isShahabEmpty, bool isNationalCodeEmpty, bool isCustomerTypeEmpty, bool isNameValid)
        {
            var paramList = new List<string>();

            if (isShahabEmpty)
                paramList.Add("Shahab");
            if (isNationalCodeEmpty)
                paramList.Add("NationalCode");
            if (isCustomerTypeEmpty)
                paramList.Add("CustomerType");
            if (!isNameValid)
                paramList.Add("Name For LegalCustomer/ FirstName - LastName For RealCustomer");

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