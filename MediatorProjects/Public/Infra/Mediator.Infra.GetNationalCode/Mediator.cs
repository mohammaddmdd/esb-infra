using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Infra.GetNationalCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                List<ServiceRequestModel> req = new List<ServiceRequestModel>();

                //if (requestModel.SourceIBans == null && requestModel.SourceDeposits == null)
                //{
                //    logger.LogWarning("srcAndDest are null");
                //    dispatcherMessage.IsPreMediationStep = true;
                //    return;
                //}

                if (((JToken)requestModel.DepositNumberOrIBAN).Type == JTokenType.Array)
                    req = ((JToken)requestModel.DepositNumberOrIBAN).ToObject<List<string>>()
                        .Select(a => new ServiceRequestModel() { DepositNumberOrIBAN = a })
                        .ToList();
                else
                    req = new List<int>() { 1 }.Select(a => new ServiceRequestModel() { DepositNumberOrIBAN = (string)requestModel.DepositNumberOrIBAN })
                        .ToList();

                req = req.Where(a => !string.IsNullOrWhiteSpace(a.DepositNumberOrIBAN)).ToList();

                if (!dispatcherMessage.GetExtraValue<bool>("CoreIquiryCalled"))
                {
                    dispatcherMessage.SetExtraValue("CoreIquiryCalled", true);
                    dispatcherMessage.SetExtraValue("IsPodInquiry", false);
                    req = req
                        .Where(a => !IsPodAccount(a.DepositNumberOrIBAN, dispatcherMessage, logger))
                        .ToList()
                        .DistinctBy(a => a.DepositNumberOrIBAN)
                        .ToList();


                    if (req == null || !req.Any())
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    dispatcherMessage.SecondaryBodyBytes = req.ToJson().ConvertToBytes();
                }
                else if (dispatcherMessage.ApiOptions.Any(a => a.Key.ToLower() == "bankname") && dispatcherMessage.ApiOptions["BankName"].ToSafeString().ToLower() == "pasargad")
                {
                    dispatcherMessage.SetExtraValue("IsPodInquiry", true);

                    req = req
                       .Where(a => IsPodAccount(a.DepositNumberOrIBAN, dispatcherMessage, logger))
                       .ToList()
                       .DistinctBy(a => a.DepositNumberOrIBAN)
                       .Select(a => new ServiceRequestModel
                       {
                           DepositNumberOrIBAN = a.DepositNumberOrIBAN,
                           Sheba = a.DepositNumberOrIBAN.ToLower().StartsWith("ir") ? a.DepositNumberOrIBAN : null,
                           DepositNumber = !a.DepositNumberOrIBAN.ToLower().StartsWith("ir") ? a.DepositNumberOrIBAN : null,
                       })
                       .ToList();

                    logger.LogInformation("Try to get Pod AccountInfo");

                    if (req == null || !req.Any())
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    dispatcherMessage.SecondaryBodyBytes = req.ToJson().ConvertToBytes();
                }
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                dispatcherMessage.SetExtraValue("req", req);

            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, ex.Message);
                dispatcherMessage.IsPreMediationStep = true;
            }
        }

        private bool IsPodAccount(string depOrIban, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            try
            {
                if (!dispatcherMessage.ApiOptions.ContainsKey("PodIbanPattern") || !dispatcherMessage.ApiOptions.ContainsKey("PodDepositNumberPattern"))
                    return false;

                var podIBanPart = dispatcherMessage.ApiOptions["PodIbanPattern"];
                var podDepositPart = dispatcherMessage.ApiOptions["PodDepositNumberPattern"];
                if (depOrIban.ToLower().StartsWith("ir") && depOrIban.Substring(4, 8) == podIBanPart)
                    return true;

                if (depOrIban.Contains(".") && (depOrIban.SplitString(".")?.Length == 2 || (depOrIban.SplitString(".")?.Length == 4 && depOrIban.SplitString(".")?.FirstOrDefault() == podDepositPart)))
                    return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"IsPodAccount depOrIban: {depOrIban}");
                throw;
            }
            return false;
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode != System.Net.HttpStatusCode.RequestTimeout &&
                    dispatcherMessage.StatusCode != System.Net.HttpStatusCode.InternalServerError)
                {
                    var serviceReq = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                    var req = dispatcherMessage.GetExtraValue<List<ServiceRequestModel>>("req");
                    var srcAll = serviceReq.SourceDeposits?.Union(serviceReq.SourceIBans) ?? serviceReq.SourceIBans;
                    List<string> srcNationalCodes = new List<string>();
                    var destAll = serviceReq.DestDeposits?.Union(serviceReq.DestIBans) ?? serviceReq.DestIBans;
                    List<string> destNationalCodes = new List<string>();
                    IEnumerable<string> depositToIbanSrc = null;
                    IEnumerable<string> depositToIbanDest = null;
                    IEnumerable<string> ibanToDepositSrc = null;
                    IEnumerable<string> ibanToDepositDest = null;
                    List<string> mainNationalCodes = null;
                    List<string> mainCustomerNumbers = null;

                    if (!dispatcherMessage.GetExtraValue<bool>("IsPodInquiry"))
                    {
                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ParentEsbResponse<GetAccountInfoResponse>>();
                        if (response.IsSuccess && response.ResultData != null && response.ResultData.Any())
                        {
                            var resMapping = response.ResultData.Select((a, index) => new
                            {
                                req[index].DepositNumberOrIBAN,
                                Response = a
                            });

                            var srcResponse = resMapping
                                .SingleOrDefault(a => a.DepositNumberOrIBAN.ToCoreHashFormat() == serviceReq.srcAccountNumber)?
                                .Response;

                            mainNationalCodes = srcResponse?.
                                    ResultData?
                                   .CustomerList.Where(a => srcResponse.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                                   .Select(a => (string.IsNullOrWhiteSpace(a.NationalCode) ? a.NationalId : a.NationalCode).ToCoreHashFormat())?.Where(a => a != null).ToList() ?? new List<string>();

                            mainCustomerNumbers = srcResponse
                                ?.ResultData
                                ?.CustomerList.Where(a => srcResponse.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                                .Select(a => a.CustomerId.ToCoreHashFormat())?.ToList() ?? new List<string>();

                            srcAll = serviceReq.SourceDeposits?.Union(serviceReq.SourceIBans) ?? serviceReq.SourceIBans;

                            var srcResponses = srcAll
                                .Select(a => resMapping.FirstOrDefault(b => b.DepositNumberOrIBAN.ToCoreHashFormat() == a)?.Response).ToList();
                            srcResponses.ForEach(c =>
                            {
                                var response = c?.ResultData?.CustomerList
                                 ?.Where(a => c.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                                 .Select(a => (string.IsNullOrWhiteSpace(a?.NationalCode) ? a?.NationalId : a?.NationalCode)?.ToCoreHashFormat())?.ToList() ?? new List<string>() { };

                                if (response != null)
                                    srcNationalCodes.AddRange(response.Where(a => !srcNationalCodes.Contains(a)));
                            });


                            destAll = serviceReq.DestDeposits?.Union(serviceReq.DestIBans) ?? serviceReq.DestIBans;

                            var destResponses = destAll
                                .Select(a => resMapping.FirstOrDefault(b => b.DepositNumberOrIBAN.ToCoreHashFormat() == a)?.Response).ToList();
                            destResponses.ForEach(c =>
                            {
                                var response = c?.ResultData?.CustomerList
                                 ?.Where(a => c.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                                 .Select(a => (string.IsNullOrWhiteSpace(a?.NationalCode) ? a?.NationalId : a?.NationalCode)?.ToCoreHashFormat())?.ToList() ?? new List<string>() { };

                                if (response != null)
                                    destNationalCodes.AddRange(response.Where(a => !destNationalCodes.Contains(a)));
                            });

                            depositToIbanSrc = serviceReq.SourceDeposits?
                            .Select(a => response.ResultData
                                    .FirstOrDefault(b => b?.ResultData?.AccountNum?.ToCoreHashFormat() == a)
                                    ?.ResultData?.Iban.ToCoreHashFormat());

                            depositToIbanDest = serviceReq.DestDeposits?
                            .Select(a => response.ResultData
                                    ?.FirstOrDefault(b => b.ResultData?.AccountNum?.ToCoreHashFormat() == a)
                                    ?.ResultData?.Iban.ToCoreHashFormat());

                            ibanToDepositSrc = serviceReq.SourceIBans?
                           .Select(a => response.ResultData
                                   .FirstOrDefault(b => b?.ResultData?.Iban?.ToCoreHashFormat() == a)
                                   ?.ResultData?.AccountNum.ToCoreHashFormat());

                            ibanToDepositDest = serviceReq.DestIBans?
                               .Select(a => response.ResultData
                                       ?.FirstOrDefault(b => b.ResultData?.Iban?.ToCoreHashFormat() == a)
                                       ?.ResultData?.AccountNum.ToCoreHashFormat());
                        }
                        else dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            RsCode = 1,
                            Message = dispatcherMessage.EndPointResponse
                        }.ToJson();
                    }
                    else
                    {
                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ParentEsbResponse<PodServiceResponse>>();
                        if (response.IsSuccess && response.ResultData != null && response.ResultData.Any())
                        {
                            var resMapping = response.ResultData.Select((a, index) => new
                            {
                                req[index].DepositNumberOrIBAN,
                                Response = a
                            });

                            var srcResponse = resMapping
                                .SingleOrDefault(a => a.DepositNumberOrIBAN.ToCoreHashFormat() == serviceReq.srcAccountNumber)?
                                .Response;

                            mainNationalCodes = new List<string>{ srcResponse?.
                                     ResultData?.PodAccount?.NationalCode?.ToCoreHashFormat() };

                            mainCustomerNumbers = new List<string>{ srcResponse
                                 ?.ResultData?.PodAccount?.PasargadCustomerNumber };

                            var srcResponses = srcAll
                                .Select(a => resMapping.FirstOrDefault(b => b.DepositNumberOrIBAN.ToCoreHashFormat() == a)?.Response).ToList();

                            srcResponses.ForEach(c =>
                            {
                                var nationalCode = c?.ResultData?.PodAccount?.NationalCode?.ToCoreHashFormat();

                                if (response != null && !srcNationalCodes.Contains(nationalCode))
                                    srcNationalCodes.Add(nationalCode);
                            });

                            var destResponses = destAll
                                .Select(a => resMapping.FirstOrDefault(b => b.DepositNumberOrIBAN.ToCoreHashFormat() == a)?.Response).ToList();

                            destResponses.ForEach(c =>
                            {
                                var nationalCode = c?.ResultData?.PodAccount?.NationalCode?.ToCoreHashFormat();

                                if (response != null && !destNationalCodes.Contains(nationalCode))
                                    destNationalCodes.Add(nationalCode);
                            });

                            depositToIbanSrc = serviceReq.SourceDeposits?
                                .Select(a => response.ResultData
                                        ?.FirstOrDefault(b => b?.ResultData?.PodAccount?.DepositAccountNumber?.ToCoreHashFormat() == a || b?.ResultData?.PodAccount?.DepositNumber?.ToCoreHashFormat() == a)
                                        ?.ResultData?.PodAccount?.Sheba?.ToCoreHashFormat());

                            depositToIbanDest = serviceReq.DestDeposits?
                                .Select(a => response.ResultData
                                        ?.FirstOrDefault(b => b?.ResultData?.PodAccount?.DepositAccountNumber?.ToCoreHashFormat() == a || b?.ResultData?.PodAccount?.DepositNumber?.ToCoreHashFormat() == a)
                                        ?.ResultData?.PodAccount?.Sheba?.ToCoreHashFormat());

                            ibanToDepositSrc = serviceReq.SourceIBans?
                               .Select(a => response.ResultData
                                       ?.FirstOrDefault(b => b?.ResultData?.PodAccount?.Sheba?.ToCoreHashFormat() == a)
                                       ?.ResultData?.PodAccount?.DepositAccountNumber?.ToCoreHashFormat());

                            ibanToDepositDest = serviceReq.DestIBans?
                                .Select(a => response.ResultData
                                        ?.FirstOrDefault(b => b?.ResultData?.PodAccount?.Sheba?.ToCoreHashFormat() == a)
                                        ?.ResultData?.PodAccount?.DepositAccountNumber?.ToCoreHashFormat());
                        }
                        else dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            RsCode = 1,
                            Message = dispatcherMessage.EndPointResponse
                        }.ToJson();
                    }

                    var mainNationalCodesPrevStep = dispatcherMessage.GetExtraValue<List<string>>("mainNationalCodes");
                    var mainCustomerNumbersPrevStep = dispatcherMessage.GetExtraValue<List<string>>("mainCustomerNumbers");
                    var srcNationalCodesPrevStep = dispatcherMessage.GetExtraValue<List<string>>("srcNationalCodes");
                    var destNationalCodesPrevStep = dispatcherMessage.GetExtraValue<List<string>>("destNationalCodes");


                    if (mainNationalCodesPrevStep != null)
                        mainNationalCodes = mainNationalCodes.Union(mainNationalCodesPrevStep).ToList();
                    if (mainCustomerNumbersPrevStep != null)
                        mainCustomerNumbers = mainCustomerNumbers.Union(mainCustomerNumbersPrevStep).ToList();
                    if (srcNationalCodesPrevStep != null)
                        srcNationalCodes = srcNationalCodes.Union(srcNationalCodesPrevStep).ToList();
                    if (destNationalCodesPrevStep != null)
                        destNationalCodes = destNationalCodes.Union(destNationalCodesPrevStep).ToList();

                    dispatcherMessage.SetExtraValue("mainNationalCodes", mainNationalCodes.Where(a => !string.IsNullOrWhiteSpace(a)).ToList());
                    dispatcherMessage.SetExtraValue("mainCustomerNumbers", mainCustomerNumbers.Where(a => !string.IsNullOrWhiteSpace(a)).ToList());
                    dispatcherMessage.SetExtraValue("srcNationalCodes", srcNationalCodes.Where(a => !string.IsNullOrWhiteSpace(a)).ToList());
                    dispatcherMessage.SetExtraValue("destNationalCodes", destNationalCodes.Where(a => !string.IsNullOrWhiteSpace(a)).ToList());

                    serviceReq.DestDeposits = serviceReq.DestDeposits.Union(ibanToDepositDest).Distinct().ToList();
                    serviceReq.SourceIBans = serviceReq.SourceIBans.Union(depositToIbanSrc).Distinct().ToList();
                    serviceReq.SourceDeposits = serviceReq.SourceDeposits.Union(ibanToDepositSrc).Distinct().ToList();
                    serviceReq.DestIBans = serviceReq.DestIBans.Union(depositToIbanDest).Distinct().ToList();

                    var requestDic = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString());
                    requestDic["DestDeposits"] = serviceReq.DestDeposits != null && serviceReq.DestDeposits.Any(a => !string.IsNullOrWhiteSpace(a)) ? JToken.FromObject(serviceReq.DestDeposits.Where(a => !string.IsNullOrWhiteSpace(a))) : new JArray();
                    requestDic["srcIBan"] = serviceReq.SourceIBans != null && serviceReq.SourceIBans.Any(a => !string.IsNullOrWhiteSpace(a)) ? JToken.FromObject(serviceReq.SourceIBans.Where(a => !string.IsNullOrWhiteSpace(a))) : new JArray();
                    requestDic["SourceDeposits"] = serviceReq.SourceDeposits != null && serviceReq.SourceDeposits.Any(a => !string.IsNullOrWhiteSpace(a)) ? JToken.FromObject(serviceReq.SourceDeposits.Where(a => !string.IsNullOrWhiteSpace(a))) : new JArray();
                    requestDic["destIBan"] = serviceReq.DestIBans != null && serviceReq.DestIBans.Any(a => !string.IsNullOrWhiteSpace(a)) ? JToken.FromObject(serviceReq.DestIBans.Where(a => !string.IsNullOrWhiteSpace(a))) : new JArray();

                    dispatcherMessage.BodyBytes = requestDic.ToJson().ConvertToBytes();
                }
                else dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    RsCode = 1,
                    Message = dispatcherMessage.EndPointResponse
                }.ToJson();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
        }
    }
}
