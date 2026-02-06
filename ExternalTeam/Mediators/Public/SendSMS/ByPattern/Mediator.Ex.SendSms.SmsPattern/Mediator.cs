using Mediator.Ex.SendSms.SmsPattern.Extensions;
using Mediator.Ex.SendSms.SmsPattern.Helpers;
using Mediator.Ex.SendSms.SmsPattern.Models;
using Mediator.Ex.SendSms.SmsPattern.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.RegularExpressions;

namespace Mediator.Ex.SendSms.SmsPattern
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                body = body.StartsWith('[') ? body : '[' + body + ']';

                var inputRequest = body.JsonDeserialize<List<InputRequest>>();
                foreach (var item in inputRequest)
                    item.Validate();

                List<string> autorizedTextMappingsMobile = null;
                List<string> textMappingSmsTypeList = null;

                var strTextMappingSmsTypeList = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TextMappingSmsTypeList);
                if (!string.IsNullOrWhiteSpace(strTextMappingSmsTypeList))
                    textMappingSmsTypeList = strTextMappingSmsTypeList.SplitString(",")?.ToList();

                foreach (var input in inputRequest)
                {
                    Dictionary<string, string> smsTypeListForReplace = null;
                    bool changeSmsType = false;
                    var newSmsType = string.Empty;
                    if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeListForReplace", out var strSmsTypeListForReplace) && !string.IsNullOrEmpty(strSmsTypeListForReplace))
                        smsTypeListForReplace = strSmsTypeListForReplace.SplitString(",")?.Select(s => s.SplitString(":")).ToDictionary(key => key[0]?.ToLower(), val => val[1]);

                    string[] wordListForReplace = null;
                    if (smsTypeListForReplace != null && smsTypeListForReplace.Any(s => s.Key.Equals(input.SmsType, StringComparison.OrdinalIgnoreCase)))
                    {
                        smsTypeListForReplace.TryGetValue(input.SmsType.ToLower(), out newSmsType);

                        if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-WordListForReplace", out var strWordListForReplace) && !string.IsNullOrEmpty(strWordListForReplace))
                            wordListForReplace = strWordListForReplace.SplitString(",");

                        input.MessageBody = CommonExtension.ToPersianString(input.MessageBody);
                        if (wordListForReplace != null && wordListForReplace.Any(s => input.MessageBody.Contains(s)))
                            changeSmsType = true;
                    }
                    #region BalanceChange

                    var isRemoveBalance = false;
                    if (wordListForReplace.AnyNotNull())
                    {
                        foreach (var item in wordListForReplace)
                        {
                            if (input.MessageBody.IndexOf(item) >= 0)
                            {
                                isRemoveBalance = true;
                                break;
                            }
                        }
                    }
                    if (isRemoveBalance && dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeRemoveBalance", out var strRemoveBalance))
                        input.MessageBody = Regex.Replace(input.MessageBody, strRemoveBalance, "");

                    #endregion
                    if (textMappingSmsTypeList != null && textMappingSmsTypeList.Any(a => a.Equals(input.SmsType, StringComparison.OrdinalIgnoreCase)))
                    {
                        var strTextMappingsMobileWhiteList = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TextMappingsMobileWhiteList);
                        if (!string.IsNullOrEmpty(strTextMappingsMobileWhiteList))
                        {
                            var textMappingsMobileWhiteList = strTextMappingsMobileWhiteList.SplitString(",")?.ToList();
                            if (textMappingsMobileWhiteList.AnyNotNull())
                                autorizedTextMappingsMobile = textMappingsMobileWhiteList?.Intersect(inputRequest.SelectMany(s => s.MobileNumbers))?.ToList();
                        }

                        var isActice = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TextMappingsIsActive);
                        var textMappingsIsActive = (isActice?.ToSafeBool() ?? false) || (autorizedTextMappingsMobile.AnyNotNull());

                        if (textMappingsIsActive)
                        {
                            Dictionary<string, List<string>> textMappingsSkip = null;
                            var isChangeBody = true;

                            var strTextMappingsSkipList = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TextMappingsSkipList);
                            if (!string.IsNullOrEmpty(strTextMappingsSkipList))
                            {
                                textMappingsSkip = strTextMappingsSkipList
                                                   .SplitString("||").Select(c => c.SplitString("~~"))
                                                   .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                            }

                            if (textMappingsSkip != null && textMappingsSkip.TryGetValue(input.SmsType.ToLower(), out var textMappingsSkipList) && textMappingsSkipList.AnyNotNull())
                            {
                                foreach (var item in textMappingsSkipList)
                                {
                                    if (input.MessageBody.IndexOf(item) >= 0)
                                    {
                                        isChangeBody = false;
                                        break;
                                    }
                                }
                            }
                            #region BodyChange
                            if (isChangeBody)
                            {
                                Dictionary<string, Dictionary<string, string>> smsTypeTextMappings = null;
                                Dictionary<string, Dictionary<string, string>> smsTypeDateMappings = null;
                                Dictionary<string, List<string>> textChangeByletter = null;
                                Dictionary<string, List<string>> textRemoveByIndex = null;
                                Dictionary<string, List<string>> skipTextChangeLetter = null;

                                var strSmsTypeTextMappings = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SmsTypeTextMappings);
                                if (!string.IsNullOrEmpty(strSmsTypeTextMappings))
                                {
                                    smsTypeTextMappings = strSmsTypeTextMappings
                                                       .SplitString("||").Select(c => c.SplitString("~~"))
                                                       .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").Select(s => s.Split("==")).ToDictionary(key2 => key2[0], val2 => val2[1]));
                                }

                                var strTextChangeByletter = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SmsTypeTextChangeByLetter);
                                if (!string.IsNullOrEmpty(strTextChangeByletter))
                                {
                                    textChangeByletter = strTextChangeByletter
                                   .SplitString("||").Select(c => c.SplitString("~~"))
                                   .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                                }

                                var strTextRemoveByIndex = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SmsTypeTextRemoveByIndex);
                                if (!string.IsNullOrEmpty(strTextRemoveByIndex))
                                {
                                    textRemoveByIndex = strTextRemoveByIndex
                                   .SplitString("||").Select(c => c.SplitString("~~"))
                                   .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                                }

                                var strSkipTextChangeLetter = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SmsTypeSkipTextChangeLetter);
                                if (!string.IsNullOrEmpty(strSkipTextChangeLetter))
                                {
                                    skipTextChangeLetter = strSkipTextChangeLetter
                                   .SplitString("||").Select(c => c.SplitString("~~"))
                                   .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                                }

                                var strSmsTypeDateMapping = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SmsTypeDateMappings);
                                if (!string.IsNullOrWhiteSpace(strSmsTypeDateMapping))
                                {
                                    smsTypeDateMappings = strSmsTypeDateMapping.SplitString("||")
                                        .Select(c => c.SplitString("~~"))
                                        .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").Select(s => s.Split("==")).ToDictionary(key2 => key2[0], val2 => val2[1]));
                                }

                                List<string> skipTextList = null;
                                if (skipTextChangeLetter != null && skipTextChangeLetter.TryGetValue(input.SmsType.ToLower(), out var skipTextChangeLetterList) && skipTextChangeLetterList.AnyNotNull())
                                    skipTextList = skipTextChangeLetterList;

                                input.MessageBody = Regex.Replace(input.MessageBody, @"[\n]", "@@n@@");
                                input.MessageBody = Regex.Replace(input.MessageBody, @"[\r]", "@@r@@");
                                input.MessageBody = Regex.Replace(input.MessageBody, @"[\t]", "@@t@@");
                                input.MessageBody = input.MessageBody.ToPersianString();

                                if (textChangeByletter != null && textChangeByletter.TryGetValue(input.SmsType.ToLower(), out var changeByletterDic) && changeByletterDic.AnyNotNull())
                                {
                                    foreach (var obj in changeByletterDic)
                                    {
                                        var temp = obj.Split("==");

                                        if (input.MessageBody.IndexOf(temp[0]) > -1)
                                        {
                                            var secondTemp = temp[1].Split("^^");
                                            if (skipTextList == null || !skipTextList.Any() || !skipTextList.Any(a => a.Equals(secondTemp[0])))
                                                input.MessageBody = input.MessageBody.Replace(secondTemp[0], secondTemp[1]);
                                        }
                                    }
                                }

                                if (textRemoveByIndex != null && textRemoveByIndex.TryGetValue(input.SmsType.ToLower(), out var removeItemsDic) && removeItemsDic.AnyNotNull())
                                {
                                    foreach (var obj in removeItemsDic)
                                    {
                                        var tempo = obj.Split("==");
                                        var remove = new KeyValuePair<int, int>(!string.IsNullOrEmpty(tempo[0]) ? input.MessageBody.IndexOf(tempo[0]) : 0, !string.IsNullOrEmpty(tempo[1]) ? input.MessageBody.IndexOf(tempo[1]) : input.MessageBody.Length);

                                        if (remove.Key < 0 || remove.Value < 0) continue;

                                        var tempMessage = input.MessageBody.Substring(remove.Key, remove.Value);
                                        input.MessageBody = input.MessageBody.Remove(remove.Key, remove.Value);

                                        if (skipTextList.AnyNotNull())
                                        {
                                            foreach (var skipText in skipTextList)
                                            {
                                                var temp = skipText.Split("==");

                                                var skipIndex = tempMessage.IndexOf(skipText[0]);
                                                if (skipIndex >= 0)
                                                {
                                                    input.MessageBody = input.MessageBody.Insert(remove.Key, temp[0]);

                                                    var secondTemp = temp[1].Split("^^");

                                                    if (secondTemp != null)
                                                    {
                                                        if (!string.IsNullOrEmpty(secondTemp[0]))
                                                            input.MessageBody = input.MessageBody.Insert(remove.Key, secondTemp[0]);
                                                        if (!string.IsNullOrEmpty(secondTemp[1]))
                                                            input.MessageBody = input.MessageBody.Insert(remove.Key + temp[0].Length, secondTemp[1]);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                if (smsTypeTextMappings.Any() && smsTypeTextMappings.TryGetValue(input.SmsType?.ToLower(), out var textMappingsList) && textMappingsList.AnyNotNull())
                                {
                                    foreach (var map in textMappingsList)
                                        input.MessageBody = input.MessageBody.Replace(map.Key, map.Value);
                                }

                                if (smsTypeDateMappings.Any() && smsTypeDateMappings.TryGetValue(input.SmsType?.ToLower(), out var dateMapping) && dateMapping.AnyNotNull())
                                {
                                    foreach (var map in dateMapping)
                                    {
                                        var dateRgx = new Regex(map.Key);
                                        input.MessageBody = dateRgx.Replace(input.MessageBody, map.Value);
                                    }
                                }

                                input.MessageBody = input.MessageBody.Replace("@@n@@", "\n");
                                input.MessageBody = input.MessageBody.Replace("@@r@@", "\r");
                                input.MessageBody = input.MessageBody.Replace("@@t@@", "\t");
                            }
                            #endregion
                        }
                    }

                    if (changeSmsType)
                        input.SmsType = newSmsType;
                    var changedInput = inputRequest.ToJson();
                    dispatcherMessage.SetExtraValue("IncommingRequestChangedBody", changedInput);
                    dispatcherMessage.SetExtraValue("IncommingSmsType", input.SmsType);
                }
                dispatcherMessage.BodyBytes = inputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnKnownError);
            }
        }
    }
}