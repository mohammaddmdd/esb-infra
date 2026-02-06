using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.Models.Common;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace Fanap.IPG.Common.IPGApplication
{
    public static class CoreModuleManagement
    {
        private static readonly Mutex Mutex = new Mutex();
        private static bool _needUpdate;
        internal static DateTime CurrentVersionDateTime;

        private static List<CoreModuleModel> _CoreModulesCollection;

        private static List<CoreModuleModel> CoreModulesCollection
        {
            get
            {
                if (_CoreModulesCollection == null)
                    GeCoreModulesFromUtilityService();

                return _CoreModulesCollection;
            }
        }

        public static ICoreModuleModel GetCoreModuleByName(string moduleName)
        {
            ICoreModuleModel res = null;
            try
            {
                res = CoreModulesCollection.SingleOrDefault(a => a.Name == moduleName);

                if (res == null)
                    throw new LocalException("Module not found", Messages.RecordNotFound);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                ex.Data.SafeAdd("moduleName", moduleName);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }



        public static List<ICoreModuleModel> GetAllCoreModules()
        {
            var res = new List<ICoreModuleModel>();
            try
            {
                res = CoreModulesCollection.Cast<ICoreModuleModel>().ToList();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }

        public static void Update()
        {
            _needUpdate = true;
            GeCoreModulesFromUtilityService();
        }
        private static void GeCoreModulesFromUtilityService()
        {
            StaticLogger.Logger.Information("Try to GeCoreModulesFromUtilityService.");
            try
            {
                Mutex.WaitOne();
                if (_CoreModulesCollection != null && !_needUpdate)
                    return;


                var request = new System.Net.Http.HttpRequestMessage
                {
                    RequestUri = new Uri(System.Configuration.ConfigurationManager.AppSettings["UtilityServiceAddress"] + "GetCoreModules"),
                    Method = System.Net.Http.HttpMethod.Post
                };

                var client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var response = client.SendAsync(request).Result;

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Bad response from utility service. [response.StatusCode]: {response.StatusCode}, requestUri: {request.RequestUri.AbsoluteUri}.");

                //var serviceResult = response.Content.ToActionResult();

                //var productModels = serviceResult.ResultData.JsonDeserialize<List<CoreModuleModel>>();
                //CurrentVersionDateTime = serviceResult.TransDate.JsonDeserialize<DateTime>();
                //UpdateCoreModules(productModels);

                _needUpdate = false;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            finally
            {
                Mutex.ReleaseMutex();
            }

            StaticLogger.Logger.Information("GeCoreModulesFromUtilityService Finished.");
        }
        public static void UpdateCoreModules(List<CoreModuleModel> newCoreModules)
        {
            StaticLogger.Logger.Information("Try to UpdateCoreModules.");
            try
            {
                if (_CoreModulesCollection == null)
                {
                    _CoreModulesCollection = newCoreModules;
                    StaticLogger.Logger.Information("<-------------- CoreModules initialized -------------->");
                    return;
                }

                foreach (var item in newCoreModules)
                {
                    var coreModule = _CoreModulesCollection.FirstOrDefault(a => a.Id == item.Id);

                    if (coreModule == null)
                    {
                        _CoreModulesCollection.Add(item);
                        StaticLogger.Logger.Information($"New CoreModules received. id: {item.Id}, Name:{item.Name}.");
                        continue;
                    }

                    if (coreModule.Name != item.Name)
                    {
                        coreModule.Name = item.Name;
                        StaticLogger.Logger.Information($"product updated. Id: {item.Id}, NameOldValue: {coreModule.Name}, NameNewValue: {item.Name}.");
                    }

                    if (coreModule.ArrayProps != item.ArrayProps)
                    {
                        coreModule.ArrayProps = item.ArrayProps;
                        StaticLogger.Logger.Information($"CoreModules updated. Id: {item.Id}, ArrayPropsOldValue: {coreModule.ArrayProps}, ArrayPropsNewValue: {item.ArrayProps}.");
                    }

                    if (coreModule.Type != item.Type)
                    {
                        coreModule.Type = item.Type;
                        StaticLogger.Logger.Information($"CoreModules updated. Id: {item.Id}, TypeOldValue: {coreModule.Type}, TypeNewValue: {item.Type}.");
                    }

                    if (coreModule.XML != item.XML)
                    {
                        coreModule.XML = item.XML;
                        StaticLogger.Logger.Information($"CoreModules updated. id: {item.Id}, XMLOldValue: {coreModule.XML}, XmlNewValue: {item.XML}.");
                    }
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            StaticLogger.Logger.Information("UpdateCoreModules Finished.");
        }
    }
}

