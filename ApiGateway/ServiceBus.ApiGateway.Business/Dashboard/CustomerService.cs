using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business;
using System.Text.RegularExpressions;
using System.Text;
using System.Net.Http;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Security.Cryptography;
using System.Net;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Microsoft.AspNetCore.Identity;
using ServiceBus.Dashboard.Core.Business.Entities;
using System.Net.Mail;
using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Castle.Core.Resource;
using ServiceBus.ApiGateway.Business.Service;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class CustomerService : ICustomerService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IClientExceptionFactory _clientExceptionFactory;
        private readonly ICustomerExceptionFactory _customerExceptionFactory;
        private readonly GeneralOptions generalOptions;
        private readonly SendSMSOptions sendSMSOptions;
        private readonly SendMailOptions sendMailOptions;
        private readonly ILogger _logger;
        private readonly UserManager<User> userManager;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;

        public CustomerService(BaseContext context, IDashboardCacheService cacheService, IClientExceptionFactory clientExceptionFactory,
            ICustomerExceptionFactory customerExceptionFactory,
            GeneralOptions generalOptions,
            SendSMSOptions sendSMSOptions,
            SendMailOptions sendMailOptions,
            ILogger<CustomerService> logger,
            UserManager<User> userManager,
            IBulkUpdateFieldService bulkUpdateFieldService
            )
        {
            this.context = context;
            this.cacheService = cacheService;
            _clientExceptionFactory = clientExceptionFactory;
            _customerExceptionFactory = customerExceptionFactory;
            this.generalOptions = generalOptions;
            this.sendSMSOptions = sendSMSOptions;
            this.sendMailOptions = sendMailOptions;
            _logger = logger;
            this.userManager = userManager;
            _bulkUpdateFieldService = bulkUpdateFieldService;
        }

        public Task AddCustomerAsync(Customer customer)
        {
            customer.RegisterDate = DateTime.Now;

            context.Customers.Add(customer);

            return context.SaveChangesAsync(true);
        }

        public async Task<bool> CanDeleteCustomerAsync(int customerId)
        {
            bool result = !await context
                .Clients
                .AnyAsync(s => s.CustomerId == customerId);

            result &= !await context
                .Subscriptions
                .AnyAsync(s => s.Client.CustomerId == customerId);

            return result;

        }

        public async Task DeleteCustomerAsync(int customerId)
        {
            Customer customer = await GetCustomerAsync(customerId);
            if (customer == null)
                throw _customerExceptionFactory.CustomerNotFound(customerId);

            //bool canDelete = await CanDeleteCustomerAsync(customerId);
            //if (!canDelete)
            //{
            //    throw _customerExceptionFactory.InvalidCustomerDelete(customerId);
            //}

            //foreach (var client in customer.Clients.ToList())
            //{
            //    await cacheService.RemoveClientAsync(client.Id);
            //    context.Clients.Remove(client);
            //}

            context.Customers.Remove(customer);

            try
            {
                await context.SaveChangesAsync(true);
            }
            catch (Exception ex)
            {
                throw _customerExceptionFactory.InvalidCustomerDelete(customerId);
            }

            //foreach (var client in customer.Clients.ToList())
            //{
            //    await cacheService.RemoveClientAsync(client.Id);
            //}
        }

        public Task<List<Customer>> GetCustomersAsync()
        {
            return context
                .Customers
                //.Include(c => c.Clients)
                .ToListAsync();
        }

        public async Task<Customer> GetCustomerAsync(int customerId)
        {
            Customer customer = await context.Customers
                .FirstOrDefaultAsync(c => c.Id == customerId);


            if (customer == null)
            {
                throw _customerExceptionFactory.CustomerNotFound(customerId);
            }

            return customer;
        }


        public async Task<Customer> GetCustomerWithClientsAsync(int customerId)
        {
            Customer customer = await context.Customers
                .Include(c => c.Clients)
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
            {
                throw _customerExceptionFactory.CustomerNotFound(customerId);
            }

            return customer;
        }

        public void UpdateClient(Client client)
        {
            context.Entry(client).State = EntityState.Modified;
        }

        public async Task UpdateCustomerClients(int customerId, bool isSendSms, IEnumerable<ClientUpdateModel> clients)
        {
            await CheckCustomerIsExist(customerId);
            await CheckDuplicateApiKey(clients);

            int[] changedIds = clients.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<Client> toBeModifiedClients =
                await context.Clients.Include(m => m.ClientAccounts).Where(c => changedIds.Contains(c.Id) && c.CustomerId == customerId).ToListAsync();
            int wrongId = changedIds.Where(i => !toBeModifiedClients.Select(c => c.Id).Contains(i)).FirstOrDefault();
            if (wrongId > 0)
            {
                throw _clientExceptionFactory.ClientNotBelongToCustomer(wrongId, customerId);
            }

            List<ClientUpdateModel> addedclients = clients.Where(c => c.EntityStatus == EntityStatus.Added).ToList();
            DateTime now = DateTime.Now;
            List<ClientSendSmsModel> sendPasswordSmsList = new List<ClientSendSmsModel>();
            List<ClientSendSmsModel> sendStaticPasswordSmsList = new List<ClientSendSmsModel>();
            List<ClientSendSmsModel> sendBasicPasswordSmsList = new List<ClientSendSmsModel>();


            foreach (var addedclient in addedclients)
            {
                //if (!string.IsNullOrEmpty(addedclient.Nickname))
                //{
                //    var dupClientInfoCustomerNos = context.Clients.Any(c => c.CIFAuthNickname == addedclient.Nickname);
                //    if (dupClientInfoCustomerNos)
                //        throw _clientExceptionFactory.DuplicateCIFAuthPassword(addedclient.Nickname);
                //}

                Client client = new Client
                {
                    ApiKey = addedclient.ApiKey,
                    CustomerId = customerId,
                    Enabled = addedclient.IsEnabled,
                    Name = addedclient.Name,
                    CryptographyResponsePublicKey = addedclient.CryptographyResponsePublicKey,
                    PublicKey = addedclient.PublicKey,
                    CIFAuthNickname = addedclient.Nickname,
                    CIFAuthPassword = addedclient.Password,
                    CIFStaticPassword = addedclient.CIFStaticPassword,
                    MobileNumber = addedclient.MobileNumber,
                    RegisterDate = now,
                    ValidAccounts = addedclient.ValidAccounts,
                    OrganizationCode = addedclient.OrganizationCode,
                    BasicAuthUsername = addedclient.BasicAuthUsername,
                    BasicAuthPassword = addedclient.BasicAuthPassword,
                    BasicAuthGateIndex = addedclient.BasicAuthGateIndex,
                    BasicAuthGateType = addedclient.BasicAuthGateType
                };

                if (isSendSms)
                    FillSmsList(sendPasswordSmsList, sendStaticPasswordSmsList, sendBasicPasswordSmsList, addedclient);

                client.CIFAuthPassword = IsValidSHA1(addedclient.Password) ? addedclient.Password : Cryptography.ToSHA1(client.CIFAuthPassword);
                client.CIFStaticPassword = IsValidSHA1(addedclient.CIFStaticPassword) ? addedclient.CIFStaticPassword : Cryptography.ToSHA1(client.CIFAuthPassword);
                client.BasicAuthPassword = IsValidSHA1(addedclient.BasicAuthPassword) ? addedclient.BasicAuthPassword : Cryptography.ToSHA1(client.BasicAuthPassword);

                context.Clients.Add(client);
            }

            IEnumerable<ClientUpdateModel> modifiedClients = clients.Where(c => c.EntityStatus == EntityStatus.Modified);

            int[] modifiedIds = modifiedClients.Select(c => c.Id).ToArray();
            Client toBeModifiedClient = null;
            foreach (var modifiedclient in modifiedClients)
            {
                toBeModifiedClient = toBeModifiedClients.Find(c => c.Id == modifiedclient.Id);
                if (toBeModifiedClient == null)
                {
                    throw _clientExceptionFactory.ClientNotFound(modifiedclient.Id);
                }

                //if (!string.IsNullOrEmpty(modifiedclient.Nickname))
                //{
                //    var dupClientInfoCustomerNos = context.Clients.Any(c => c.Id != modifiedclient.Id && c.CIFAuthNickname == modifiedclient.Nickname);
                //    if (dupClientInfoCustomerNos)
                //        throw _clientExceptionFactory.DuplicateCIFAuthPassword(modifiedclient.Nickname);
                //}

                toBeModifiedClient.ApiKey = modifiedclient.ApiKey;
                toBeModifiedClient.Enabled = modifiedclient.IsEnabled;
                toBeModifiedClient.Name = modifiedclient.Name;
                toBeModifiedClient.PublicKey = modifiedclient.PublicKey;
                toBeModifiedClient.CryptographyResponsePublicKey = modifiedclient.CryptographyResponsePublicKey;
                toBeModifiedClient.CIFAuthNickname = modifiedclient.Nickname;

                if (isSendSms)
                    FillSmsList(sendPasswordSmsList, sendStaticPasswordSmsList, sendBasicPasswordSmsList, modifiedclient);

                toBeModifiedClient.ValidAccounts = modifiedclient.ValidAccounts;
                toBeModifiedClient.OrganizationCode = modifiedclient.OrganizationCode;
                toBeModifiedClient.SSOClientId = modifiedclient.SSOClientId;
                toBeModifiedClient.MobileNumber = modifiedclient.MobileNumber;

                toBeModifiedClient.BasicAuthUsername = modifiedclient.BasicAuthUsername;
                toBeModifiedClient.BasicAuthGateIndex = modifiedclient.BasicAuthGateIndex;
                toBeModifiedClient.BasicAuthGateType = modifiedclient.BasicAuthGateType;

                toBeModifiedClient.CIFAuthPassword = IsValidSHA1(modifiedclient.Password) ? modifiedclient.Password : Cryptography.ToSHA1(toBeModifiedClient.CIFAuthPassword);
                toBeModifiedClient.CIFStaticPassword = IsValidSHA1(modifiedclient.CIFStaticPassword) ? modifiedclient.CIFStaticPassword : Cryptography.ToSHA1(toBeModifiedClient.CIFStaticPassword);
                toBeModifiedClient.BasicAuthPassword = IsValidSHA1(modifiedclient.BasicAuthPassword) ? modifiedclient.BasicAuthPassword : Cryptography.ToSHA1(toBeModifiedClient.BasicAuthPassword);

                await cacheService.RemoveClientAsync(toBeModifiedClient.Id);
                foreach (var item in toBeModifiedClient.ClientAccounts)
                    await cacheService.RemoveAsync(CacheKeys.AccountNoAndCIFStaticPass(toBeModifiedClients.SingleOrDefault(m => m.Id == item.ClientId).CIFStaticPassword, item.AccountNo));

            }


            IEnumerable<ClientUpdateModel> deletedClients = clients.Where(c => c.EntityStatus == EntityStatus.Deleted);
            int[] deletedIds = deletedClients.Select(c => c.Id).ToArray();
            Client toBeDeletedClient = null;
            foreach (var deletedClient in deletedClients)
            {
                toBeDeletedClient = toBeModifiedClients.Find(c => c.Id == deletedClient.Id);
                if (toBeDeletedClient == null)
                    throw _clientExceptionFactory.ClientNotFound(deletedClient.Id);

                if (await context.Subscriptions.AnyAsync(s => s.Client.Id == toBeDeletedClient.Id))
                    throw _clientExceptionFactory.InvalidClientDelete(toBeDeletedClient.Name, toBeDeletedClient.Id);

                context.Clients.Remove(toBeDeletedClient);
                try
                {
                    await context.SaveChangesAsync(true);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await cacheService.RemoveClientAsync(toBeDeletedClient.Id);

                    foreach (var item in toBeDeletedClient.ClientAccounts)
                        await cacheService.RemoveAsync(CacheKeys.AccountNoAndCIFStaticPass(toBeModifiedClient.CIFStaticPassword, item.AccountNo));
                }
            }

            await context.SaveChangesAsync(true);

            if (generalOptions.BankName.ToLower() == "sepah" && isSendSms && !string.IsNullOrEmpty(sendSMSOptions.ServerUrl))
            {
                foreach (var item in sendPasswordSmsList)
                {
                    try
                    {
                        await SendHttpReq(sendSMSOptions, item.MobileNumber, string.Format(sendSMSOptions.CIFAuthPasswordSMS, item.Password));
                    }
                    catch (Exception ex)
                    {
                        //TODO Nessary to throw Exception
                        _logger.LogError(ex, $"exception happened in sending sms for mobileNumber {item.MobileNumber}");
                        throw ex;
                    }
                }

                foreach (var item in sendStaticPasswordSmsList)
                {
                    try
                    {
                        await SendHttpReq(sendSMSOptions, item.MobileNumber, string.Format(sendSMSOptions.CIFStaticPasswordSMS, item.Password));
                    }
                    catch (Exception ex)
                    {
                        //TODO Nessary to throw Exception
                        _logger.LogError(ex, $"exception happened in sending sms for mobileNumber {item.MobileNumber}");
                        throw ex;
                    }
                }

                foreach (var item in sendBasicPasswordSmsList)
                {
                    try
                    {
                        await SendHttpReq(sendSMSOptions, item.MobileNumber, string.Format(sendSMSOptions.BasicAuthPasswordSMS, item.Password));
                    }
                    catch (Exception ex)
                    {
                        //TODO Nessary to throw Exception
                        _logger.LogError(ex, $"exception happened in sending sms for mobileNumber {item.MobileNumber}");
                        throw ex;
                    }
                }
            }
        }

        private void FillSmsList(List<ClientSendSmsModel> sendPasswordSmsList, List<ClientSendSmsModel> sendStaticPasswordSmsList, List<ClientSendSmsModel> sendBasicPasswordSmsList, ClientUpdateModel clientUpdateModel)
        {

            if (generalOptions.BankName.ToLower() != "sepah")
                return;

            if (string.IsNullOrEmpty(clientUpdateModel.MobileNumber) || (string.IsNullOrEmpty(clientUpdateModel.Password)
                && string.IsNullOrEmpty(clientUpdateModel.CIFStaticPassword)
                && string.IsNullOrEmpty(clientUpdateModel.BasicAuthPassword)))
                throw _clientExceptionFactory.InvalidValue("برای ارسال پیامک  شماره موبایل و رمز اجباری می باشد.");

            if (!string.IsNullOrEmpty(clientUpdateModel.Password) && !IsValidSHA1(clientUpdateModel.Password) || !IsValidSHA1(clientUpdateModel.PasswordMain))
            {
                if (sendSMSOptions.SendCIFAuthPasswordSMS)
                    sendPasswordSmsList.Add(new ClientSendSmsModel()
                    {
                        MobileNumber = clientUpdateModel.MobileNumber,
                        Password = !IsValidSHA1(clientUpdateModel.Password) ? clientUpdateModel.Password : clientUpdateModel.PasswordMain
                    });

                clientUpdateModel.Password = IsValidSHA1(clientUpdateModel.Password) ? clientUpdateModel.Password : Cryptography.ToSHA1(clientUpdateModel.Password);
            }

            if (!string.IsNullOrEmpty(clientUpdateModel.CIFStaticPassword) && !IsValidSHA1(clientUpdateModel.CIFStaticPassword) || !IsValidSHA1(clientUpdateModel.CIFStaticPasswordMain))
            {
                if (sendSMSOptions.SendCIFStaticPasswordSMS)
                    sendStaticPasswordSmsList.Add(new ClientSendSmsModel()
                    {
                        MobileNumber = clientUpdateModel.MobileNumber,
                        Password = !IsValidSHA1(clientUpdateModel.CIFStaticPassword) ? clientUpdateModel.CIFStaticPassword : clientUpdateModel.CIFStaticPasswordMain
                    });

                clientUpdateModel.CIFStaticPassword = IsValidSHA1(clientUpdateModel.CIFStaticPassword) ? clientUpdateModel.CIFStaticPassword : Cryptography.ToSHA1(clientUpdateModel.CIFStaticPassword);
            }

            if (!string.IsNullOrEmpty(clientUpdateModel.BasicAuthPassword) && !IsValidSHA1(clientUpdateModel.BasicAuthPassword) || !IsValidSHA1(clientUpdateModel.BasicAuthPasswordMain))
            {
                if (sendSMSOptions.SendBasicAuthPasswordSMS)
                    sendBasicPasswordSmsList.Add(new ClientSendSmsModel()
                    {
                        MobileNumber = clientUpdateModel.MobileNumber,
                        Password = !IsValidSHA1(clientUpdateModel.BasicAuthPassword) ? clientUpdateModel.BasicAuthPassword : clientUpdateModel.BasicAuthPasswordMain
                    });

                clientUpdateModel.BasicAuthPassword = IsValidSHA1(clientUpdateModel.BasicAuthPassword) ? clientUpdateModel.BasicAuthPassword : Cryptography.ToSHA1(clientUpdateModel.BasicAuthPassword);
            }
        }

        private async Task SendHttpReq(SendSMSOptions sendSMSOptions, string mobileNumber, string msg)
        {
            HttpClient _httpClient;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            var body = new
            {
                MessageBody = msg,
                MobileNumbers = new string[] { mobileNumber },
                sendSMSOptions.SmsType,
                sendSMSOptions.TerminalType,
            }.ToJson();

            var acceptVersion = "2";

            var bodyBytes = Encoding.UTF8.GetBytes(body.Trim());
            var uri = new Uri(sendSMSOptions.ServerUrl);
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{sendSMSOptions.ApiKey}#").Concat(bodyBytes).ToArray();

            var rsaPrivateKey = new CspParameters { KeyContainerName = sendSMSOptions.ApiKey };
            RSAParameters privateParam;
            var strSignedData = string.Empty;
            using (var crypto = new RSACryptoServiceProvider(rsaPrivateKey))
            {
                //crypto.FromXmlString(privateKey);
                privateParam = crypto.ExportParameters(true);
                var xmlKeyString = crypto.ToXmlString(true);
                strSignedData = await SignRsa(xmlKeyString, dataToSign, "SHA1", "pkcs1");
            }

            var headers = new Dictionary<string, string> { { "ApiKey", sendSMSOptions.ApiKey }, { "Signature", strSignedData }, { "AcceptVersion", acceptVersion } };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;
                }

                var httpResponse = _httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
                if (httpResponse.StatusCode != HttpStatusCode.OK)
                    throw new Exception("Error in sending sms. " + responseBody);

            }

        }

        public async Task<string> SignRsa(string key, byte[] dataToSign, string algorithm, string padding = null)
        {
            string result;
            var signaturePadding = RSASignaturePadding.Pkcs1;
            try
            {
                HashAlgorithmName hashAlgorithm;
                switch (algorithm.ToUpper())
                {
                    case "SHA1":
                        hashAlgorithm = HashAlgorithmName.SHA1;
                        break;
                    case "SHA256":
                        hashAlgorithm = HashAlgorithmName.SHA256;
                        break;
                    case "SHA348":
                        hashAlgorithm = HashAlgorithmName.SHA384;
                        break;
                    case "SHA512":
                        hashAlgorithm = HashAlgorithmName.SHA512;
                        break;
                    default:
                        hashAlgorithm = HashAlgorithmName.SHA256;
                        break;
                }
                if (!string.IsNullOrEmpty(padding))
                {
                    if (padding.ToLower() == "pkcs1")
                        signaturePadding = RSASignaturePadding.Pkcs1;
                    else if (padding.ToLower() == "pss")
                        signaturePadding = RSASignaturePadding.Pss;
                    else
                        throw new Exception("Invalid Padding Name");
                }

                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(key);
                    if (string.IsNullOrEmpty(padding))
                        result = Convert.ToBase64String(rsa.SignData(dataToSign, hashAlgorithm));
                    else
                        result = Convert.ToBase64String(rsa.SignData(dataToSign, hashAlgorithm, signaturePadding));
                }
            }
            catch (Exception ex)
            {
                throw ServiceBusClientException.SignOprationFailed(ex.Message);
            }
            return result;
        }


        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;

        }

        public async Task<Customer> UpdateCustomer(int customerId, string name, bool enabled)
        {
            Customer customer = await context.Customers.FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
                throw _customerExceptionFactory.CustomerNotFound(customerId);

            customer.Name = name;
            customer.Enabled = enabled;

            try
            {
                await context.SaveChangesAsync(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
            }
            finally
            {
                int maxClientsToDeleteCacheThreshold = 500;

                List<int> clientIdist = await context.Clients
                    .Where(c => c.CustomerId == customerId)
                    .Take(maxClientsToDeleteCacheThreshold)
                    .Select(c => c.Id)
                    .ToListAsync();

                List<Task> cacheTasks = new();

                foreach (var clientId in clientIdist)
                {
                    cacheTasks.Add(cacheService.RemoveClientAsync(clientId));
                }

                try
                {
                    await Task.WhenAll(cacheTasks);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "error while bulk deleting the caches of the clients related to the requested customerId.");
                    throw;
                }
            }
            return customer;
        }

        public async Task<bool> BulkUpdateEnabledFieldAsync(IEnumerable<int> customersIds, bool enabled, CancellationToken cancellationToken)
        {
            if (!customersIds?.Any() ?? false)
                throw new ArgumentException("customers ids to be updated is null or empty.");

            var customers = await context.Customers
                .Where(x => customersIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (customers == null || !customers.Any())
                throw new ArgumentException("Not any customers associated to the given customers ids were found");

            if (customers.Count < customersIds.Count())
                throw new ArgumentException("Some of the requested customers not found.");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<Customer, int, bool>(context, customersIds, enabled,
                x => x.Id, x => x.Enabled, cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                int maxClientsToDeleteCacheThreshold = 500;

                List<int> clientIdist = await context.Clients
                    .Where(c => customersIds.Contains(c.CustomerId))
                    .Take(maxClientsToDeleteCacheThreshold)
                    .Select(c => c.Id)
                    .ToListAsync(cancellationToken);

                List<Task> cacheTasks = new();

                foreach (var clientId in clientIdist)
                {
                    cacheTasks.Add(cacheService.RemoveClientAsync(clientId));
                }

                try
                {
                    await Task.WhenAll(cacheTasks);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "error while bulk deleting the caches of the clients related to the requested customersIds.");
                    throw;
                }
            }

            return result;
        }

        private async Task CheckDuplicateApiKey(IEnumerable<ClientUpdateModel> clients)
        {
            var checkDuplicateResult = clients.GroupBy(c => c.ApiKey).Select(group => new
            {
                ApiKey = group.Key,
                Count = group.Count()
            });
            var duplicateItem = checkDuplicateResult.Where(d => d.Count > 1).FirstOrDefault();
            if (duplicateItem != null)
            {
                throw _clientExceptionFactory.DuplicateApiKey(duplicateItem.ApiKey);
            }

            IEnumerable<ClientUpdateModel> addedclients = clients.Where(c => c.EntityStatus == EntityStatus.Added);
            IEnumerable<ClientUpdateModel> modifiedClients = clients.Where(c => c.EntityStatus == EntityStatus.Modified);
            List<string> addedApiKeys = addedclients.Select(a => a.ApiKey).ToList();
            List<string> modifiedApiKeys = modifiedClients.Select(a => a.ApiKey).ToList();
            List<int> modifiedIds = modifiedClients.Select(a => a.Id).ToList();
            Client client = await context.Clients.Where(c => (addedApiKeys.Contains(c.ApiKey))
              || (modifiedApiKeys.Contains(c.ApiKey) && !modifiedIds.Contains(c.Id)))
              .FirstOrDefaultAsync();
            if (client != null)
            {
                throw _clientExceptionFactory.DuplicateApiKey(client.ApiKey);
            }
        }

        private async Task CheckCustomerIsExist(int customerId)
        {
            if (!await context.Customers.AnyAsync(c => c.Id == customerId))
            {
                throw _customerExceptionFactory.CustomerNotFound(customerId);
            }
        }

        private bool IsValidSHA1(String s)
        {
            if (!string.IsNullOrWhiteSpace(s))
                return Regex.IsMatch(s, "^[a-fA-F0-9]{40}$");

            return true;
        }

        public async Task<string> SetSHA1(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
                throw _clientExceptionFactory.InvalidValue("برای رمزنگاری مقدار را وارد کنید");
            else if (IsValidSHA1(command))
                throw _clientExceptionFactory.InvalidValue("مقدار به صورت رمزنگاری میباشد");

            return Cryptography.ToSHA1(command);
        }

        public async Task SendResetCodeSms(string userName)
        {
            var user = (await GetAccoutsAsync()).FirstOrDefault(s => s.UserName.ToLower() == userName.ToLower() && s.Enable);
            if (user == null)
                throw _clientExceptionFactory.InvalidValue("کاربر موجود نمیباشد ");

            if (string.IsNullOrEmpty(user.PhoneNumber))
                throw _clientExceptionFactory.InvalidValue("کاربر دارای شماره موبایل نمیباشد  ");

            try
            {
                var resetCode = GetResetCode();
                await SendHttpReq(sendSMSOptions, user.PhoneNumber, string.Format(sendSMSOptions.ResetCodeMessage, resetCode));
                await cacheService.SetUserResetCodeAsync(user.Id, resetCode, new TimeSpan(0, 2, 0));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"exception happened in sending sms for mobileNumber {user.PhoneNumber}");
                throw ex;
            }
        }

        public async Task SendResetCodeMail(string userName)
        {
            var user = (await GetAccoutsAsync()).FirstOrDefault(s => s.UserName.ToLower() == userName.ToLower() && s.Enable);
            if (user == null)
                throw _clientExceptionFactory.InvalidValue("کاربر موجود نمیباشد ");

            if (string.IsNullOrEmpty(user.Email))
                throw _clientExceptionFactory.InvalidValue("کاربر دارای شماره آدرس ایمیل نمیباشد  ");
            try
            {
                var resetCode = GetResetCode();
                //await SendHttpReqMailDirect(sendMailOptions, user.Email, string.Format(sendMailOptions.ResetCodeMessage, resetCode));
                await SendHttpReqMail(sendMailOptions, user.Email, string.Format(sendMailOptions.ResetCodeMessage, resetCode));
                await cacheService.SetUserResetCodeAsync(user.Id, resetCode, new TimeSpan(0, 2, 0));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"exception happened in sending mail for email address {user.Email}");
                throw ex;
            }
        }

        private Task<List<User>> GetAccoutsAsync()
        {
            return userManager.Users.ToListAsync();
        }

        private string GetResetCode()
        {
            Random r = new Random();
            return r.Next(100000, 900000).ToString();
        }

        private async Task SendHttpReqMailDirect(SendSMSOptions sendSMSOptions, string mailAddress, string msg)
        {
            try
            {
                var message = new MailMessage();
                message.From = new MailAddress("a.najarnezhad@dotin.ir");
                mailAddress = "a.najarnezhad@dotin.ir";
                message.To.Add(mailAddress);
                message.Subject = "ResetCode";
                message.Body = msg;

                var smtp = new SmtpClient("smtp.gmail.com"); //new SmtpClient("10.100.0.57");//new SmtpClient("smtp.gmail.com"); //new SmtpClient("smtp.mail.yahoo.com")
                smtp.Port = 587;//25;
                smtp.EnableSsl = false;
                //smtp.Credentials = new NetworkCredential("test@gmail.com", "********");
                smtp.SendCompleted += new SendCompletedEventHandler(smtp_SendCompleted);
                //smtp.SendAsync(message, message.Subject);
                smtp.Send(message);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, $"exception happened in sending mail for email address {mailAddress}");
                throw ex;
            }

        }

        void smtp_SendCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Cancelled == true)
            {
                //"Email sending cancelled!"
            }
            else if (e.Error != null)
            {
                //e.Error.Message;
            }
            else
            {
                //"Email sent sucessfully!"
            }
        }

        private async Task SendHttpReqMail(SendMailOptions sendMailOptions, string mailAddress, string msg)
        {
            HttpClient _httpClient;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            var body = new
            {
            }.ToJson();

            var acceptVersion = "2";

            var bodyBytes = Encoding.UTF8.GetBytes(body.Trim());
            var uri = new Uri(sendMailOptions.ServerUrl);
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{sendMailOptions.ApiKey}#").Concat(bodyBytes).ToArray();

            var rsaPrivateKey = new CspParameters { KeyContainerName = sendMailOptions.ApiKey };
            RSAParameters privateParam;
            var strSignedData = string.Empty;
            using (var crypto = new RSACryptoServiceProvider(rsaPrivateKey))
            {
                //crypto.FromXmlString(privateKey);
                privateParam = crypto.ExportParameters(true);
                var xmlKeyString = crypto.ToXmlString(true);
                strSignedData = await SignRsa(xmlKeyString, dataToSign, "SHA1", "pkcs1");
            }

            var headers = new Dictionary<string, string> { { "ApiKey", sendMailOptions.ApiKey }, { "Signature", strSignedData }, { "AcceptVersion", acceptVersion } };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    //byteArrayContent.Headers.Add("Content-Type", "application/json");
                    byteArrayContent.Headers.Add("Content-Type", "multipart/form-data");
                    //httpRequest.Content = byteArrayContent;
                    var multipartFormData = new MultipartFormDataContent();
                    multipartFormData.Add(new StringContent(sendMailOptions.MailFrom), "From");
                    multipartFormData.Add(new StringContent(mailAddress), "To");
                    multipartFormData.Add(new StringContent(sendMailOptions.Subject), "Subject");
                    multipartFormData.Add(new StringContent(msg), "Body");
                    multipartFormData.Add(new StringContent(sendMailOptions.Password), "Password");
                    multipartFormData.Add(new StringContent(sendMailOptions.ConnectionName), "ConnectionName");
                    httpRequest.Content = multipartFormData;
                }

                var httpResponse = _httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
                if (httpResponse.StatusCode != HttpStatusCode.OK)
                    throw new Exception("Error in sending mail. " + responseBody);

            }

        }

    }

}