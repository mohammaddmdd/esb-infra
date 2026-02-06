using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SmsNotifStatus.Inquiry.Order.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.SmsNotifStatus.Inquiry.Order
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

                var input = inputRequest.First();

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

                    input.MessageBody = ToPersianString(input.MessageBody);
                    if (wordListForReplace != null && wordListForReplace.Any(s => input.MessageBody.Contains(s)))
                        changeSmsType = true;
                }


                #region BalanceChange

                var isRemoveBalance = false;
                if (wordListForReplace != null && wordListForReplace.Any())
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

                List<string> autorizedTextMappingsMobile = null;
                List<string> textMappingSmsTypeList = null;

                if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-TextMappingSmsTypeList", out var strTextMappingSmsTypeList) && !string.IsNullOrEmpty(strTextMappingSmsTypeList))
                    textMappingSmsTypeList = strTextMappingSmsTypeList.SplitString(",")?.ToList();

                if (textMappingSmsTypeList != null && textMappingSmsTypeList.Any(a => a.Equals(input.SmsType, StringComparison.OrdinalIgnoreCase)))
                {
                    if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-TextMappingsMobileWhiteList", out var strTextMappingsMobileWhiteList) && !string.IsNullOrEmpty(strTextMappingsMobileWhiteList))
                    {
                        var textMappingsMobileWhiteList = strTextMappingsMobileWhiteList.SplitString(",")?.ToList();
                        if (textMappingsMobileWhiteList.Any())
                            autorizedTextMappingsMobile = textMappingsMobileWhiteList?.Intersect(inputRequest.SelectMany(s => s.MobileNumbers))?.ToList();
                    }

                    var textMappingsIsActive = (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-TextMappingsIsActive", out var isActice) && (isActice?.ToSafeBool() ?? false))
                                               || (autorizedTextMappingsMobile != null && autorizedTextMappingsMobile.Any());

                    if (textMappingsIsActive)
                    {
                        Dictionary<string, List<string>> textMappingsSkip = null;
                        var isChangeBody = true;
                        #region BodyChange
                        if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-TextMappingsSkipList", out var strTextMappingsSkipList) && !string.IsNullOrEmpty(strTextMappingsSkipList))
                        {
                            textMappingsSkip = strTextMappingsSkipList
                                               .SplitString("||").Select(c => c.SplitString("~~"))
                                               .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                        }

                        if (textMappingsSkip != null && textMappingsSkip.TryGetValue(input.SmsType.ToLower(), out var textMappingsSkipList) && textMappingsSkipList != null && textMappingsSkipList.Any())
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

                        if (isChangeBody)
                        {
                            Dictionary<string, Dictionary<string, string>> smsTypeTextMappings = null;
                            Dictionary<string, Dictionary<string, string>> smsTypeDateMappings = null;
                            Dictionary<string, List<string>> textChangeByletter = null;
                            Dictionary<string, List<string>> textRemoveByIndex = null;
                            Dictionary<string, List<string>> skipTextChangeLetter = null;

                            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeTextMappings", out var strSmsTypeTextMappings) && !string.IsNullOrEmpty(strSmsTypeTextMappings))
                            {
                                smsTypeTextMappings = strSmsTypeTextMappings
                                                   .SplitString("||").Select(c => c.SplitString("~~"))
                                                   .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").Select(s => s.Split("==")).ToDictionary(key2 => key2[0], val2 => val2[1]));
                            }

                            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeTextChangeByLetter", out var strTextChangeByletter) && !string.IsNullOrEmpty(strTextChangeByletter))
                            {
                                textChangeByletter = strTextChangeByletter
                               .SplitString("||").Select(c => c.SplitString("~~"))
                               .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                            }

                            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeTextRemoveByIndex", out var strTextRemoveByIndex) && !string.IsNullOrEmpty(strTextRemoveByIndex))
                            {
                                textRemoveByIndex = strTextRemoveByIndex
                               .SplitString("||").Select(c => c.SplitString("~~"))
                               .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                            }

                            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeSkipTextChangeLetter", out var strSkipTextChangeLetter) && !string.IsNullOrEmpty(strSkipTextChangeLetter))
                            {
                                skipTextChangeLetter = strSkipTextChangeLetter
                               .SplitString("||").Select(c => c.SplitString("~~"))
                               .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").ToList());
                            }

                            if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypeDateMappings", out var strSmsTypeDateMapping) && !string.IsNullOrWhiteSpace(strSmsTypeDateMapping))
                            {

                                smsTypeDateMappings = strSmsTypeDateMapping.SplitString("||").Select(c => c.SplitString("~~"))
                                                   .ToDictionary(key => key[0]?.ToLower(), val => val[1].SplitString(";;").Select(s => s.Split("==")).ToDictionary(key2 => key2[0], val2 => val2[1]));
                            }

                            List<string> skipTextList = null;
                            if (skipTextChangeLetter != null && skipTextChangeLetter.TryGetValue(input.SmsType.ToLower(), out var skipTextChangeLetterList) && skipTextChangeLetterList != null && skipTextChangeLetterList.Any())
                                skipTextList = skipTextChangeLetterList;

                            input.MessageBody = Regex.Replace(input.MessageBody, @"[\n]", "@@n@@");
                            input.MessageBody = Regex.Replace(input.MessageBody, @"[\r]", "@@r@@");
                            input.MessageBody = Regex.Replace(input.MessageBody, @"[\t]", "@@t@@");
                            input.MessageBody = ToPersianString(input.MessageBody);

                            if (textChangeByletter != null && textChangeByletter.TryGetValue(input.SmsType.ToLower(), out var changeByletterDic) && changeByletterDic != null && changeByletterDic.Any())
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

                            if (textRemoveByIndex != null && textRemoveByIndex.TryGetValue(input.SmsType.ToLower(), out var removeItemsDic) && removeItemsDic != null && removeItemsDic.Any())
                            {
                                foreach (var obj in removeItemsDic)
                                {
                                    var tempo = obj.Split("==");
                                    var remove = new KeyValuePair<int, int>(!string.IsNullOrEmpty(tempo[0]) ? input.MessageBody.IndexOf(tempo[0]) : 0, !string.IsNullOrEmpty(tempo[1]) ? input.MessageBody.IndexOf(tempo[1]) : input.MessageBody.Length);

                                    if (remove.Key < 0 || remove.Value < 0) continue;

                                    var tempMessage = input.MessageBody.Substring(remove.Key, remove.Value);
                                    input.MessageBody = input.MessageBody.Remove(remove.Key, remove.Value);

                                    if (skipTextList != null && skipTextList.Any())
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

                            if (smsTypeTextMappings.Any() && smsTypeTextMappings.TryGetValue(input.SmsType?.ToLower(), out var textMappingsList) && textMappingsList != null && textMappingsList.Any())
                            {
                                foreach (var map in textMappingsList)
                                    input.MessageBody = input.MessageBody.Replace(map.Key, map.Value);
                            }

                            if (smsTypeDateMappings.Any() && smsTypeDateMappings.TryGetValue(input.SmsType?.ToLower(), out var dateMapping) && dateMapping != null && dateMapping.Any())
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
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SMSNOTIFSTATUS.INQUIRY", OutputRequest.Set(inputRequest.First()).ToJson());
                dispatcherMessage.SetExtraValue("IncommingRequest", body);
                dispatcherMessage.SetExtraValue("IncommingRequestChangedBody", changedInput);
                dispatcherMessage.SetExtraValue("IncommingSmsType", input.SmsType);
                dispatcherMessage.SetExtraValue("IncommingMobileNumber", inputRequest.First().MobileNumbers.FirstOrDefault());
                dispatcherMessage.BodyBytes = changedInput.ConvertToBytes();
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

        private string ToPersianString(string text)
        {
            var dic = new Dictionary<string, string>() {

                { "ك", "ک" },
                { "دِ", "د" },
                { "بِ", "ب" },
                { "زِ", "ز" },
                { "ذِ", "ذ" },
                { "شِ", "ش" },
                { "سِ", "س" },
                { "ى", "ی" },
                { "ي", "ی" },
                { "١", "۱" },
                { "٢", "۲" },
                { "٣", "۳" },
                { "٤", "۴" },
                { "٥", "۵" },
                { "٦", "۶" },
                { "٧", "۷" },
                { "٨", "۸" },
                { "٩", "۹" },
                { "٠", "۰" }
            };

            foreach (var item in dic)
                text = text.Replace(item.Key, item.Value);

            return text;
        }

    }
}