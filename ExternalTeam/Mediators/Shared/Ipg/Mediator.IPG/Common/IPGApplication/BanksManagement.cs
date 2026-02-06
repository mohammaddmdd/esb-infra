using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.Models.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace Fanap.IPG.Common.IPGApplication
{
    public class BanksManagement
    {
        private static readonly Mutex Mutex = new Mutex();
        private static bool _needUpdate;
        internal static DateTime CurrentVersionDateTime;
        private static List<BanksModel> _banksCollection;

        private static List<BanksModel> BanksCollection
        {
            get
            {
                if(_banksCollection == null)
                    GetBanksFromUtilityService();

                return _banksCollection;
            }
        }

        private readonly ILogger logger;
        private readonly DispatcherMessage dispatcherMessage;
        private readonly IRequestManager requestManager;
        private readonly IBackendCacheService cacheService;

        public BanksManagement(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            requestManager = _requestManager;
            cacheService = _cacheService;
        }

        public static IBankModel GetBankByBin(int bin)
        {
            IBankModel res = null;
            try
            {
                res = BanksCollection.SingleOrDefault(a => a.Bin == bin);

                if (res == null)
                    throw new LocalException("Bank not found", Messages.IncorrectCardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                ex.Data.Add("Bank Bin", bin);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }
        public static IBankModel GetBankByCardNumber(string cardNumber)
        {
            IBankModel res = null;
            try
            {
                var bin = cardNumber.Replace("-", "").Substring(0, 6).ToSafeInt();

                if (bin.ToSafeString().Length != 6)
                    throw new LocalException("Wrong cardNumber", Messages.IncorrectCardNumber);

                res = GetBankByBin(bin);

                if (res == null)
                    throw new LocalException("Bank not found", Messages.IncorrectCardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                ex.Data.Add("cardNumber", cardNumber);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }
        public static List<IBankModel> GetAllBanks()
        {
            var res = new List<IBankModel>();
            try
            {
                res = BanksCollection.Cast<IBankModel>().ToList();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }
        public static IBankModel CurrentBank => GetCurrentBank();

        private static IBankModel GetCurrentBank()
        {
            IBankModel currentBank = null;
            try
            {
                var settings = SettingsManagement.GetSettings<IFanapIpgCommonSetting>();
                currentBank = GetBankByBin(settings.FirstBin.ToSafeInt()) ?? GetBankByBin(settings.SecondBin.ToSafeInt());
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return currentBank;
        }

        public static void Update()
        {
            _needUpdate = true;
            GetBanksFromUtilityService();
        }
        private static void GetBanksFromUtilityService()
        {
            StaticLogger.Logger.Information("Try to GetBanksFromUtilityService.");
            try
            {
                Mutex.WaitOne();
                if (_banksCollection != null && !_needUpdate)
                    return;
                
                var request = new System.Net.Http.HttpRequestMessage
                {
                    RequestUri = new Uri(System.Configuration.ConfigurationManager.AppSettings["UtilityServiceAddress"] + "GetBanks"),
                    Method = System.Net.Http.HttpMethod.Post,
                };

                var client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var response = client.SendAsync(request).Result;

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Bad response from utility service. [response.StatusCode]: {response.StatusCode}, requestUri: {request.RequestUri.AbsoluteUri}.");

               // var serviceResult = response.Content.ToActionResult();

                //var bankList = serviceResult.ResultData.JsonDeserialize<List<BanksModel>>();
                //CurrentVersionDateTime = serviceResult.TransDate.JsonDeserialize<DateTime>();
                //UpdateBanks(bankList);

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

            StaticLogger.Logger.Information("GetBanksFromUtilityService Finished.");
        }
        public static void UpdateBanks(List<BanksModel> newBanks)
        {
            StaticLogger.Logger.Information("Try to UpdateBanks.");
            try
            {
                if (_banksCollection == null)
                {
                    _banksCollection = newBanks;
                    StaticLogger.Logger.Information("<-------------- Banks initialized -------------->");
                    return;
                }

                foreach (var item in newBanks)
                {
                    var bank = _banksCollection.FirstOrDefault(a => a.Bin == item.Bin);

                    if (bank == null)
                    {
                        _banksCollection.Add(item);
                        StaticLogger.Logger.Information($"New bank is received. Bin: {item.Bin}, FaName: {item.FaName}, EnName: {item.EnName}");
                        continue;
                    }

                    if (bank.EnName != item.EnName)
                    {
                        bank.EnName = item.EnName;
                        StaticLogger.Logger.Information($"bank is updated. Bin: {item.Bin}, EnNameOldValue: {bank.EnName}, EnNameNewValue: {item.EnName}");
                    }

                    if (bank.FaName != item.FaName)
                    {
                        bank.FaName = item.FaName;
                        StaticLogger.Logger.Information($"bank is updated. Bin: {item.Bin}, FaNameOldValue: {bank.FaName}, FaNameNewValue: {item.FaName}");
                    }

                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            StaticLogger.Logger.Information("UpdateBanks Finished.");
        }
    }
}
