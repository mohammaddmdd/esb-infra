using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace ServiceBus.ApiGateway.Core.Business.Models
{

    public sealed record ClientModel : BaseRedisInputModel
    {
        private ClientModel asyncData = null;
        public int Id { get; set; }
        public bool Enabled { get; set; }
        public bool? EnabledCustomer { get; set; }
        public string PublicKey { get; set; }
        public int CustomerId { get; set; }
        public string CryptographyResponsePublicKey { get; set; }
        public string CryptographyRequestPrivateKey { get; set; }
        public string ApiKey { get; set; }
        public string CIFNickname { get; set; }
        public string CIFPassword { get; set; }
        public string BasicAuthUsername { get; set; }
        public string BasicAuthPassword { get; set; }
        public string BasicAuthGateIndex { get; set; }
        public string BasicAuthGateType { get; set; }
        public string RedirectAddresses { get; set; }
        public int? ArdInvoiceVerificationTimeout { get; set; }
        public string Name { get; set; }
        public string SharedSecret { get; set; }
        public List<string> OrganizationCodes { get; set; } = new List<string>();
        private string validAccounts;
        public string ValidAccounts
        {
            get
            {
                var accounts = validAccounts.ToSafeString().SplitString(",").ToList();
                if (AccountNumbers.Any())
                    accounts.AddRange(AccountNumbers.Select(a => a.AccountNo));

                return string.Join(",", accounts.Distinct());
            }
            set { validAccounts = value; }
        }
        public string SSOClientId { get; set; }
        public string MobileNumber { get; set; }
        public string CIFStaticPassword { get; set; }
        public List<string> Ips { get; set; } = new List<string>();
        // Ips inso are also inside ClientIps but we keep that field for backward compatibility such as previous caches
        public List<ClientIpModel> ClientIps { get; set; } = new();
        public List<StaticValueModel> StaticValues { get; set; } = new List<StaticValueModel>();
        public List<ClientAccountModel> AccountNumbers { get; set; } = new List<ClientAccountModel>();

        private async Task<ClientModel> InitializeAsyncBaseAuth(IRequestManager requestManager, byte[] bodyBytes, params string[] rootNameStrings)
        {
            MemoryStream stream = new MemoryStream(bodyBytes);
            var element = XElement.Load(stream);
            foreach (var rootNameString in rootNameStrings)
            {
                var clientString = element.Descendants().SingleOrDefault(n => n.Name.LocalName == rootNameString)?.ToSafeString();
                if (string.IsNullOrWhiteSpace(clientString)) continue;
                BasicAuthClientInfo clientInfo;

                if (rootNameString.ToLower() == "clientinfo")
                {
                    //Because some xml has 2 sequence
                    var clientInfoXml = element.Descendants().SingleOrDefault(n => n.Name.LocalName.ToLower() == "clientinfo");
                    clientInfo = new BasicAuthClientInfo
                    {
                        sequence = clientInfoXml?.Descendants().SingleOrDefault(n => n.Name.LocalName == "sequence")?.Value,
                        gateIndex = clientInfoXml?.Descendants().SingleOrDefault(n => n.Name.LocalName == "gateIndex")?.Value,
                        gateType = clientInfoXml?.Descendants().SingleOrDefault(n => n.Name.LocalName == "gateType")?.Value,
                        userCredentials = new userCredentials
                        {
                            userName = clientInfoXml?.Descendants().SingleOrDefault(n => n.Name.LocalName == "userName")?.Value,
                            userPassword = clientInfoXml?.Descendants().SingleOrDefault(n => n.Name.LocalName == "userPassword")?.Value
                        }
                    };
                }
                else
                {
                    var serializer = new XmlSerializer(typeof(BasicAuthClientInfo), new XmlRootAttribute(rootNameString));
                    StringReader stringReader = new StringReader(clientString);
                    clientInfo = (BasicAuthClientInfo)serializer.Deserialize(stringReader);
                }

                try
                {
                    if (clientInfo.IsValid())
                    {
                        asyncData = await requestManager.GetBasicAuthClient(clientInfo);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    StaticLogger.Logger.Information($"AuthenticationFaild. request: {element}");
                    throw;
                }
            }
            return asyncData;
        }

        /// <summary>
        /// Creating an instance in order to use in Sepah Base Authentication 
        /// </summary>
        /// <param name="requestManager"></param>
        /// <param name="bodyBytes"></param>
        /// <param name="rootNameStrings">The name of the possible root element names, currently arg0 and clientInfo</param>
        /// <returns></returns>
        public static async Task<ClientModel> CreateAsyncBaseAuth(IRequestManager requestManager, byte[] bodyBytes, params string[] rootNameStrings)
        {
            var ret = new ClientModel();
            var client = await ret.InitializeAsyncBaseAuth(requestManager, bodyBytes, rootNameStrings);
            if (client == null || !(client.Enabled == true && client.EnabledCustomer == true))
            {
                object[] dataArray = {
                    "description", @"",
                    "errorCode", "101001",
                    "errorMessage", "شما مجوز دسترسی به این سرویس را ندارید",
                    "exceptionDate", DateTime.Now.GetShamsiDateString(),
                    "exceptionTime", DateTime.Now.GetTimeString()
                };
                throw ASManagerGateException.NotLoginError("شما مجوز دسترسی به این سرویس را ندارید", "NO_ACCESS", dataArray);// @tl 400 bad request
            }
            return client;
        }

        /// <summary>
        /// checks to see if requested redirect address exists in the client's redirect addresses (ip, and port)
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public bool IsRedirectAddressValid(string address)
        {
            if (string.IsNullOrWhiteSpace(RedirectAddresses))
                return false;

            var redirectAddresses = RedirectAddresses.Split(',');
            var urlToCompare = new Uri(address);
            foreach (var redirectAddress in redirectAddresses)
            {
                var redirectUri = new Uri(redirectAddress);
                if (redirectUri.Authority == urlToCompare.Authority)
                    return true;
            }
            return false;
        }
    }
}
