using Fanap.IPG.Common.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Fanap.IPG.Common.IPGApplication
{
    public static class TopupProductManagement
    {
        private static readonly Mutex Mutex = new Mutex();
        private static bool _needUpdate;
        internal static DateTime CurrentVersionDateTime;

        private static List<TopupProductModel> _topupProductsCollection;

        private static List<TopupProductModel> TopupProductsCollection
        {
            get
            {
                if (_topupProductsCollection == null)
                    GeTopupProductsFromUtilityService();

                return _topupProductsCollection;
            }
        }

        public static ITopupProductModel GetTopupProductByVerifyIndex(string verifyIndex)
        {
            ITopupProductModel res = null;
            try
            {
                res = TopupProductsCollection.SingleOrDefault(a => a.VerifyIndex == verifyIndex && !a.IsVoucher);

                if (res == null)
                    throw new LocalException("Product not found", Messages.RecordNotFound);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                ex.Data.SafeAdd("VerifyIndex", verifyIndex);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }

        public static List<TopupProductModel> GetTopupProductsByCompany(int company)
        {
            List<TopupProductModel> res = new List<TopupProductModel>();

            try
            {
                res = TopupProductsCollection.Where(a => a.Company == company && !a.IsVoucher).ToList();

                if (!res.Any())
                    throw new LocalException("No products found", Messages.RecordNotFound);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                ex.Data.SafeAdd("Company", company);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }

        public static List<ITopupProductModel> GetAllTopupProducts(bool justActiveProducts = true)
        {
            var res = new List<ITopupProductModel>();
            try
            {
                res = TopupProductsCollection.Cast<ITopupProductModel>().Where(a => (a.IsActive == justActiveProducts || !justActiveProducts) && !a.IsVoucher).ToList();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }

        public static List<ITopupProductModel> GetAllVoucherProducts(bool justActiveProducts = true)
        {
            var res = new List<ITopupProductModel>();
            try
            {
                res = TopupProductsCollection.Cast<ITopupProductModel>().Where(a => (a.IsActive == justActiveProducts || !justActiveProducts) && a.IsVoucher).ToList();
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
            GeTopupProductsFromUtilityService();
        }

        private static void GeTopupProductsFromUtilityService()
        {
            StaticLogger.Logger.Information("Try to GeTopupProductsFromUtilityService.");
            try
            {
                Mutex.WaitOne();
                if (_topupProductsCollection != null && !_needUpdate)
                    return;

                var request = new System.Net.Http.HttpRequestMessage
                {
                    RequestUri = new Uri(System.Configuration.ConfigurationManager.AppSettings["UtilityServiceAddress"] + "GetTopupProducts"),
                    Method = System.Net.Http.HttpMethod.Post,
                };

                var client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var response = client.SendAsync(request).Result;

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Bad response from utility service. [response.StatusCode]: {response.StatusCode}, requestUri: {request.RequestUri.AbsoluteUri}.");

                //var serviceResult = response.Content.ToActionResult();

                //var productModels = serviceResult.ResultData.JsonDeserialize<List<TopupProductModel>>();
                //CurrentVersionDateTime = serviceResult.TransDate.JsonDeserialize<DateTime>();
                //UpdateTopupProducts(productModels);

                //_needUpdate = false;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            finally
            {
                Mutex.ReleaseMutex();
            }

            StaticLogger.Logger.Information("GeTopupProductsFromUtilityService Finished.");
        }
     
        public static void UpdateTopupProducts(List<TopupProductModel> newTopupProducts)
        {
            StaticLogger.Logger.Information("Try to UpdateTopupProducts.");
            try
            {
                if (_topupProductsCollection == null)
                {
                    _topupProductsCollection = newTopupProducts;
                    StaticLogger.Logger.Information("<-------------- TopupProdcuts initialized -------------->");
                    return;
                }

                foreach (var item in newTopupProducts)
                {
                    var topupProduct = _topupProductsCollection.FirstOrDefault(a => a.VerifyIndex == item.VerifyIndex);

                    if (topupProduct == null)
                    {
                        _topupProductsCollection.Add(item);
                        StaticLogger.Logger.Information($"New topup received. verifyIndex: {item.VerifyIndex}, desc:{item.Desc}");
                        continue;
                    }

                    if (topupProduct.Desc != item.Desc)
                    {
                        topupProduct.Desc = item.Desc;
                        StaticLogger.Logger.Information($"product updated. verifyIndex: {item.VerifyIndex}, DescOldValue: {topupProduct.Desc}, DescNewValue: {item.Desc}.");
                    }

                    if (topupProduct.ChargeType != item.ChargeType)
                    {
                        topupProduct.ChargeType = item.ChargeType;
                        StaticLogger.Logger.Information($"product updated. verifyIndex: {item.VerifyIndex}, ChargeTypeOldValue: {topupProduct.ChargeType}, ChargeTypeNewValue: {item.ChargeType}.");
                    }

                    if (topupProduct.Company != item.Company)
                    {
                        topupProduct.Company = item.Company;
                        StaticLogger.Logger.Information($"product updated. verifyIndex: {item.VerifyIndex}, CompanyOldValue: {topupProduct.Company}, CompanyNewValue: {item.Company}.");
                    }

                    if (topupProduct.AcceptableAmounts != item.AcceptableAmounts)
                    {
                        topupProduct.AcceptableAmounts = item.AcceptableAmounts;
                        StaticLogger.Logger.Information($"product updated. verifyIndex: {item.VerifyIndex}, AcceptableAmountsOldValue: {topupProduct.AcceptableAmounts}, AcceptableAmountsNewValue: {item.AcceptableAmounts}.");
                    }

                    if (topupProduct.Tax != item.Tax)
                    {
                        topupProduct.Tax = item.Tax;
                        StaticLogger.Logger.Information($"product updated. verifyIndex: {item.VerifyIndex}, TaxOldValue: {topupProduct.Tax}, TaxNewValue: {item.Tax}.");
                    }

                    if (topupProduct.IsActive != item.IsActive)
                    {
                        topupProduct.IsActive = item.IsActive;
                        StaticLogger.Logger.Information($"product updated. verifyIndex: {item.VerifyIndex}, IsActive OldValue: {topupProduct.IsActive }, IsActiveNewValue: {item.IsActive }.");
                    }

                    if (topupProduct.IsVoucher != item.IsVoucher)
                    {
                        topupProduct.IsVoucher = item.IsVoucher;
                        StaticLogger.Logger.Information($"product updated. Company: {item.Company}, IsVoucher OldValue: {topupProduct.IsVoucher }, IsVoucher NewValue: {item.IsVoucher}.");
                    }

                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            StaticLogger.Logger.Information("UpdateTopupProducts Finished.");
        }
    }
}
