using Fanap.IPG.Common.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading;


namespace Fanap.IPG.Common.IPGApplication
{

    public static partial  class Messages
    {
        private static readonly Mutex Mutex = new Mutex();
        private static bool _needUpdate;
        internal static DateTime CurrentVersionDateTime;
        private static List<IPGMessage> _messageCollection;

        private static readonly Dictionary<string, ThirdPartyMessageMapping> ThirdPartyMapping;

        static Messages()
        {
            if (ThirdPartyMapping == null)
                ThirdPartyMapping = new Dictionary<string, ThirdPartyMessageMapping>();
        }

        public static List<IPGMessage> MessageCollection
        {
            get
            {
                if(_messageCollection == null)
                    GetMessagesFromUtilityService();

                return _messageCollection;
            }
        }
        private static IIPGMessage GetPropsMesssage()
        {
            IIPGMessage result = null;
            string propName="";
            try
            {
                propName = new StackTrace().GetFrame(1).GetMethod().Name.Replace("get_", "");
                result = MessageCollection.Single(a => a.Title == propName);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"Message {propName} not found in MessageCollection.");
            }

            return result;
        }

        public static IIPGMessage GetIPGMessageByRsCode(int rsCode)
        {
            var res = UnknownError;
            try
            {
                var message = MessageCollection.FirstOrDefault(a => a.RsCode == rsCode);
                if(message != null)
                    res = message;
            }
            catch (Exception ex)
            {
                ex.Data.Add("RsCode", rsCode);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }
        //public static string GetMessageStringByTitle(string title)
        //{
        //    var res = UnknownError.MultilingualMessage;
        //    try
        //    {
        //        res = Thread.CurrentThread.CurrentUICulture.ToString() == "fa-IR"
        //            ? TitleMapping[title].FaMessage
        //            : TitleMapping[title].EnMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.Data.Add("Title", title);
        //        StaticLogger.Logger.Error(ex,ex.Message);
        //    }
        //    return res;
        //}
        public static IIPGMessage GetIPGMessageByTitle(string title)
        {
            var res = UnknownError;
            try
            {
                var message = MessageCollection.FirstOrDefault(a => a.Title.ToLower() == title.ToLower());
                if(message != null)
                    res = message;
            }
            catch (Exception ex)
            {
                ex.Data.Add("Title", title);
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            return res;
        }
        public static IIPGMessage GetThirdPartyMappedMessage(string sourceName, string srcRsCode)
        {
            var res = NoResponse;
            try
            {
                var mapping = ThirdPartyMapping[sourceName + srcRsCode];
                res = GetIPGMessageByRsCode(mapping.IPGRsCode);
            }
            catch (Exception ex)
            {
                ex.Data.Add("rsCode", srcRsCode);
                ex.Data.Add("sourceName", sourceName);
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            return res;
        }
        public static void Update()
        {
            _needUpdate = true;
            GetMessagesFromUtilityService();
        }
        private static void GetMessagesFromUtilityService()
        {
            StaticLogger.Logger.Information("Try to GetMessagesFromUtilityService.");

            try
            {
                Mutex.WaitOne();
                if (_messageCollection != null && !_needUpdate)
                    return;

                _needUpdate = false;

                //var utilityService = UtilityServiceConnectionFactory.GetConnection();
                //var serviceResult = utilityService.GetResultMessages(CurrentVersionDateTime);


                var request = new System.Net.Http.HttpRequestMessage
                {
                    RequestUri = new Uri(System.Configuration.ConfigurationManager.AppSettings["UtilityServiceAddress"] + "GetResultMessages"),
                    Method = System.Net.Http.HttpMethod.Post,
                };

                var client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var response = client.SendAsync(request).Result;
               // var serviceResult = response.Content.ToActionResult();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Bad response from utility service. [response.StatusCode]: {response.StatusCode}, requestUri: {request.RequestUri.AbsoluteUri}.");

                //CurrentVersionDateTime = serviceResult.TransDate.JsonDeserialize<DateTime>();
                //var messageList = serviceResult.ResultData.JsonDeserialize<List<IPGMessage>>();
                //var mappings = serviceResult.ExtraData[0].JsonDeserialize<List<ThirdPartyMessageMapping>>();

                //UpdateMessages(messageList);
                //UpdateThirdPartyMappings(mappings);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            finally
            {
                Mutex.ReleaseMutex();
            }

            StaticLogger.Logger.Information("GetMessagesFromUtilityService Finished.");
        }
        public static void UpdateMessages(List<IPGMessage> newMessages)
        {
            StaticLogger.Logger.Information("Try to UpdateMessages.");
            try
            {
                if (_messageCollection == null)
                {
                    _messageCollection = newMessages;
                    StaticLogger.Logger.Information("<-------------- Messages initialized -------------->");
                    return;
                }

                var props = typeof(Messages).GetProperties();
                foreach (var item in props)
                {
                    var newVal = newMessages.FirstOrDefault(a => a.Title == item.Name);
                    if (newVal != null)
                    {
                        var message = _messageCollection.FirstOrDefault(a => a.RsCode == newVal.RsCode);

                        var currentValues = (IPGMessage)item.GetValue(null, null);
                        if (currentValues != null && message != null)
                        {
                            if (currentValues.RsCode != newVal.RsCode)
                            {
                                message.RsCode = newVal.RsCode;
                                StaticLogger.Logger.Information($"SystemMessage's changed. old RsCode: {currentValues.RsCode}, new RsCode: {newVal.RsCode}");
                            }

                            if (currentValues.EnMessage != newVal.EnMessage)
                            {
                                message.EnMessage = newVal.EnMessage;
                                StaticLogger.Logger.Information($"SystemMessage's changed. old EnMessage: {currentValues.EnMessage}, new EnMessage: {newVal.EnMessage}");
                            }

                            if (currentValues.FaMessage != newVal.FaMessage)
                            {
                                message.FaMessage = newVal.FaMessage;
                                StaticLogger.Logger.Information($"SystemMessage's changed. old FaMessage: {currentValues.FaMessage}, new FaMessage: {newVal.FaMessage}");
                            }
                        }
                        else _messageCollection.Add(newVal);
                    }
                    else if (item.Name != "MessageCollection")
                        StaticLogger.Logger.Information($"Message not found in db. Title: {item.Name}");
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            StaticLogger.Logger.Information("UpdateMessages Finished.");
        }
        public static void UpdateThirdPartyMappings(List<ThirdPartyMessageMapping> newMappings)
        {
            StaticLogger.Logger.Information("Try to UpdateThirdPartyMappings.");
            try
            {
                foreach (var item in newMappings)
                    ThirdPartyMapping[item.SourceName + item.SourceRsCode] = item;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            StaticLogger.Logger.Information("UpdateThirdPartyMappings Finished.");
        }
    }
}
