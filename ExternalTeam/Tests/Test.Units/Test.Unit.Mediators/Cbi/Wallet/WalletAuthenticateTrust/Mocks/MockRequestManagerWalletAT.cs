using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Mocks
{
    public class MockRequestManagerWalletAT : MockRequestManager
    {       
        public Task<EsbCacheItem> GetCachedRequest(string cacheKey)
        {
            if (cacheKey.Contains("09123456789"))
            {
                return Task.FromResult(
                    new EsbCacheItem
                    {
                        CacheDateTime = DateTime.Now,
                        Content_Type = WalletATTestConst.TextPlain,
                        Response = RandomGenerator.StringMaker.Get(100),
                    });
            }
            return Task.FromResult(
                    new EsbCacheItem
                    {
                        CacheDateTime = DateTime.Now,
                        Content_Type = WalletATTestConst.TextPlain,
                        Response = null,
                    });
        }
       
        public Task<Message> GetResultMessageByRsCode(int rsCode)
        {
            var name = GetResxNameByValue(rsCode.ToString());

            return Task.FromResult(
                new Message()
                {
                    RsCode = rsCode,
                    FaMessage = ReadResourceComment(name),
                    EnMessage = name,
                    Title = name
                });
        }

        private static string GetResxNameByValue(string value)
        {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager(typeof(RsCodeResource));

            var entry = rm.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true)
                  .OfType<DictionaryEntry>()
                  .FirstOrDefault(e => e.Value.ToString() == value);

            var key = entry.Key.ToString();
            return key;
        }

        public static string ReadResourceComment(string FieldName)
        {
            string appDir = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string sResxPath = System.IO.Path.Combine(appDir, @"..\..\..\..\..\Test.Unit.Shared\Resources\RsCodeResource.resx");

            XmlDocument doc = new XmlDocument();
            doc.Load(sResxPath);

            if (doc != null && !string.IsNullOrEmpty(doc.InnerXml))
            {
                return doc.SelectSingleNode("root/data[@name='" + FieldName + "']")["comment"].InnerText;
            }

            return string.Empty;
        }
     
        public async Task<Message> GetThirdPartyResultMessagesOrSelectRsCode(string sourceName, string sourceRsCode, int selectRsCode = 4129, int rsCodeDef = 0)
        {
            var result = await GetThirdPartyResultMessages(sourceName, sourceRsCode);
            if (result.RsCode == rsCodeDef)
                result = await GetResultMessageByRsCode(selectRsCode);
            return result;
        }       

        public Task<EsbCacheItem> GetCachedRequest(string cacheKey, bool disable = false)
        {
            var result = new EsbCacheItem();
            result.Response = null;

            return Task.FromResult<EsbCacheItem>(result);
        }        
    }
}
