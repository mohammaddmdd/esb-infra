using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command;
using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api
{
    public static class LoggingExtensions
    {
        private static Action<ILogger, string, Exception> _createAccount;
        private static Action<ILogger, string, Exception> _changeUserRole;
        private static Action<ILogger, IEnumerable<string>, string, Exception> _addedUserRoleInfo;
        private static Action<ILogger, string, Exception> _deleteAccount;
        public static Action<ILogger, string, Exception> _resetPassword;
        public static Action<ILogger, string, Exception> _updateAccount;
        public static Action<ILogger, User, Exception> _updatedAccountInfo;
        public static Action<ILogger, string, Exception> _updateCurrentAccount;
        public static Action<ILogger, User, Exception> _updatedCurrentAccountInfo;
        public static Action<ILogger, int, Exception> _updateClient;
        public static Action<ILogger, Client, Exception> _updatedClientInfo;
        public static Action<ILogger, int, Exception> _deleteClient;
        public static Action<ILogger, int, Exception> _deleteCustomer;
        public static Action<ILogger, int, Exception> _addCustomer;
        public static Action<ILogger, Customer, Exception> _addedCustomerInfo;
        public static Action<ILogger, int, Exception> _updateCustomer;
        public static Action<ILogger, Customer, Exception> _updatedCustomerInfo;
        public static Action<ILogger, int, Exception> _updateCustomerClients;
        public static Action<ILogger, List<ClientUpdateModel>, Exception> _updatedCustomerClientsInfo;
        public static Action<ILogger, int, Exception> _updateSoapModuleApiReplaceItem;
        public static Action<ILogger, List<SoapModuleApiReplaceItemUpdateModel>, Exception> _updatedSoapModuleApiReplaceItemInfo;
        public static Action<ILogger, int, Exception> _deleteModuleEndpoint;
        public static Action<ILogger, int, Exception> _updateModuleEndpoint;
        public static Action<ILogger, ModuleEndpointUpdateModel, Exception> _updatedModuleEndpointInfo;
        public static Action<ILogger, int, Exception> _addModuleEndpoint;
        public static Action<ILogger, ModuleEndPoint, Exception> _addedModuleEndpointInfo;
        public static Action<ILogger, int, Exception> _updateModuleHeader;
        public static Action<ILogger, IEnumerable<StaticHeaderUpdateModel>, IEnumerable<TransformHeaderUpdateModel>, IEnumerable<SystemHeaderUpdateModel>, Exception> _updatedModuleHeaderInfo;
        public static Action<ILogger, Guid, Exception> _addMediator;
        public static Action<ILogger, Guid, Exception> _updateMediator;
        public static Action<ILogger, Guid, Exception> _deleteMediator;
        public static Action<ILogger, Guid, Exception> _addEndpoint;
        public static Action<ILogger, Guid, Exception> _updateEndpoint;
        public static Action<ILogger, Guid, Exception> _deleteEndpoint;
        public static Action<ILogger, Guid, Exception> _addRegexRoll;
        public static Action<ILogger, Guid, Exception> _updateRegexRoll;
        public static Action<ILogger, Guid, Exception> _deleteRegexRoll;
        public static Action<ILogger, Guid, Exception> _addMediatorRegex;
        public static Action<ILogger, Guid, Exception> _updateMediatorRegex;
        public static Action<ILogger, Guid, Exception> _deleteMediatorRegex;
        public static Action<ILogger, Guid, Exception> _addApiStep;
        public static Action<ILogger, Guid, Exception> _updateApiStep;
        public static Action<ILogger, Guid, Exception> _deleteApiStep;
        public static Action<ILogger, int, Exception> _addModule;
        public static Action<ILogger, Module, Exception> _addedModuleInfo;
        public static Action<ILogger, Mediator, Exception> _addedMediatorInfo;
        public static Action<ILogger, int, Exception> _updateModule;
        public static Action<ILogger, Module, Exception> _updatedModuleInfo;
        public static Action<ILogger, Mediator, Exception> _updatedMediatorInfo;
        public static Action<ILogger, int, Exception> _deleteModule;
        public static Action<ILogger, int, Exception> _updateModuleApi;
        public static Action<ILogger, Guid, Exception> _updateModuleApiStep;
        public static Action<ILogger, List<ModuleApiUpdateModel>, Exception> _updatedModuleApiInfo;
        public static Action<ILogger, List<MediatorRegexUpdateModel>, Exception> _updatedMediatorRegexInfo;
        public static Action<ILogger, List<ModuleApiStepUpdateModel>, Exception> _updatedModuleApiStepInfo;
        public static Action<ILogger, int, Exception> _confirmActionCompare;
        public static Action<ILogger, List<ConfirmActionCompare>, Exception> _confirmActionCompareInfo;
        public static Action<ILogger, int, Exception> _updateSubscriptionApiPrice;
        public static Action<ILogger, SubscriptionApiPrice, Exception> _updatedSubscriptionApiPriceInfo;
        public static Action<ILogger, int, Exception> _addSubscriptionApiPrice;
        public static Action<ILogger, SubscriptionApiPrice, Exception> _addedSubscriptionApiPriceInfo;
        public static Action<ILogger, int, Exception> _deleteSubscriptionApiPrice;
        public static Action<ILogger, int, Exception> _updateSubscriptionApiRule;
        public static Action<ILogger, List<SubscriptionApiRuleUpdateModel>, Exception> _updatedSubscriptionApiRuleInfo;
        public static Action<ILogger, int, Exception> _addSubscription;
        public static Action<ILogger, Subscription, Exception> _addedSubscriptionInfo;
        public static Action<ILogger, int, Exception> _updateSubscription;
        public static Action<ILogger, Subscription, Exception> _updatedSubscriptionInfo;
        public static Action<ILogger, int, Exception> _updateSubscriptionApi;
        public static Action<ILogger, List<SubscriptionApiUpdateModel>, Exception> _updatedSubscriptionApiInfo;
        public static Action<ILogger, List<SubscriptionApiAddModel>, Exception> _addedSubscriptionApiInfo;
        public static Action<ILogger, int, Exception> _updateSubscriptionEndpoints;
        public static Action<ILogger, List<SubscriptionEndpointUpdateModel>, Exception> _updatedSubscriptionEndpointsInfo;
        public static Action<ILogger, List<SubscriptionEndpointAddModel>, Exception> _addedSubscriptionEndpointsInfo;
        public static Action<ILogger, int, Exception> _deleteSubscription;
        public static Action<ILogger, int, Exception> _updateSubIpLimitation;
        public static Action<ILogger, List<SubscriptionIpLimitationUpdateModel>, Exception> _updatedSubIpLimitationInfo;
        public static Action<ILogger, List<SubscriptionIpLimitationAddModel>, Exception> _addedSubIpLimitationInfo;
        public static Action<ILogger, int, Exception> _addInvoice;
        public static Action<ILogger, Invoice, Exception> _addedInvoiceInfo;
        public static Action<ILogger, int, InvoiceState, Exception> _changeInvoiceState;
        private static Action<ILogger, int, Exception> _updateSubscriptionGroupRule;
        private static Action<ILogger, int, UpdateSubscriptionGroupRulesCommand, Exception> _updateSubscriptionGroupRuleInfo;
        public static Action<ILogger, Guid, Exception> _updateBankBin;
        public static Action<ILogger, Guid, Exception> _addBankBin;
        public static Action<ILogger, Guid, Exception> _deleteBankBin;
        public static Action<ILogger, int, Exception> _deleteSubscriptionEndPoint;

        private const int _prefixEventId = 1000;

        static LoggingExtensions()
        {
            _createAccount = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 1, "CreateAccount"),
                "Account with userName:{UserName} added.");

            _changeUserRole = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 2, "ChangeUserRole"),
                "Role of userId:{UserId} updated.");

            _addedUserRoleInfo = LoggerMessage.Define<IEnumerable<string>, string>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 3, "AddedUserRoleInfo"),
                "UserRole with roles:{@AddedUserRole},userId:{UserId} added.");

            _deleteAccount = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 4, "DeleteAccount"),
                "Account with id:{AccountId} deleted.");

            _resetPassword = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 5, "ResetPassword"),
                "Password of userId:{UserId} reset.");

            _updateAccount = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 6, "UpdateAccount"),
                "Account with id:{AccountId} updated.");

            _updatedAccountInfo = LoggerMessage.Define<User>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 7, "UpdatedAccountInfo"),
                "Account with {@UpdatedAccount} updated.");

            _updateCurrentAccount = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 8, "UpdateCurrentAccount"),
                "CurrentAccount with id:{AccountId} updated.");

            _updatedCurrentAccountInfo = LoggerMessage.Define<User>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 9, "UpdatedCurrentAccountInfo"),
                "CurrentAccount with {@UpdatedAccount} updated.");

            _updateClient = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 10, "UpdateClient"),
                "Client with id:{ClientId} updated.");

            _updatedClientInfo = LoggerMessage.Define<Client>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 11, "UpdatedClientInfo"),
                "Client with {@UpdatedClient} updated.");

            _deleteClient = LoggerMessage.Define<int>(
                LogLevel.Information,
                new EventId(_prefixEventId + 12, "DeleteClient"),
                "Client with id:{ClientId} deleted.");

            _deleteCustomer = LoggerMessage.Define<int>(
                 LogLevel.Information,
                 new EventId(_prefixEventId + 13, "DeleteCustomer"),
                 "Customer with id:{CustomerId} deleted.");

            _addCustomer = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 14, "AddCustomer"),
                "Customer with id:{CustomerId} added.");

            _addedCustomerInfo = LoggerMessage.Define<Customer>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 15, "AddedCustomerInfo"),
                "Customer with {@AddedCustomer} added.");

            _updateCustomer = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 16, "UpdateCustomer"),
                "Customer with id:{CustomerId} updated.");

            _updatedCustomerInfo = LoggerMessage.Define<Customer>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 17, "UpdatedCustomerInfo"),
                "Customer with {@UpdatedCustomer} updated.");

            _updateCustomerClients = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 18, "UpdateCustomerClients"),
                "Clients of customerId:{CustomerId} updated.");

            _updatedCustomerClientsInfo = LoggerMessage.Define<List<ClientUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 19, "UpdatedCustomerClientsInfo"),
                "CustomerClients with {@UpdateCustomerClients} updated.");

            _updateSoapModuleApiReplaceItem = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 20, "UpdateSoapModuleApiReplaceItem"),
                "SoapModuleApiReplaceItem with moduleApiId:{ModuleApiId} updated.");

            _updatedSoapModuleApiReplaceItemInfo = LoggerMessage.Define<List<SoapModuleApiReplaceItemUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 21, "UpdatedSoapModuleApiReplaceItemInfo"),
                "SoapModuleApiReplaceItem with {@UpdatedSoapModuleApiReplaceItem} updated.");

            _deleteModuleEndpoint = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 22, "DeleteModuleEndpoint"),
                "ModuleEndpoint with id:{ModuleEndpointId} deleted.");

            _updateModuleEndpoint = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 23, "UpdateModuleEndpoint"),
                "ModuleEndpoint with id:{ModuleEndpointId} updated.");

            _updatedModuleEndpointInfo = LoggerMessage.Define<ModuleEndpointUpdateModel>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 24, "UpdatedModuleEndpointInfo"),
                "ModuleEndpoint with {@UpdatedModuleEndpoint} updated.");

            _addModuleEndpoint = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 25, "AddModuleEndpoint"),
                "ModuleEndpoint with moduleId:{ModuleId} added.");

            _addedModuleEndpointInfo = LoggerMessage.Define<ModuleEndPoint>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 26, "AddedModuleEndpointInfo"),
                "ModuleEndpoint with {@AddedModuleEndPoint} added.");

            _updateModuleHeader = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 27, "UpdateModuleHeader"),
                "ModuleHeaders with moduleId:{ModuleId} updated.");

            _updatedModuleHeaderInfo = LoggerMessage.Define<IEnumerable<StaticHeaderUpdateModel>, IEnumerable<TransformHeaderUpdateModel>, IEnumerable<SystemHeaderUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 28, "UpdatedModuleHeaderInfo"),
                "ModuleHeaders with staticHeaders:{@StaticHeaders} transformHeaders:{@TransformHeaders} systemHeader:{@SystemHeader} updated.");



            _addModule = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 29, "AddModule"),
                "Module with id:{ModuleId} added.");

            _addedModuleInfo = LoggerMessage.Define<Module>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 30, "AddedModuleInfo"),
                "Module with {@AddedModule} added.");

            _updateModule = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 31, "UpdateModule"),
                "Module with id:{ModuleId} updated.");

            _updatedModuleInfo = LoggerMessage.Define<Module>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 32, "UpdatedModuleInfo"),
                "Module with {@UpdatedModule} updated.");

            _deleteModule = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 33, "DeleteModule"),
                "Module with id:{ModuleId} deleted.");

            _updateModuleApi = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 34, "UpdateModuleApi"),
                "ModuleApi with moduleId:{ModuleId} updated.");

            _updatedModuleApiInfo = LoggerMessage.Define<List<ModuleApiUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 35, "UpdatedModuleApiInfo"),
                "ModuleApi with {@UpdatedModuleApi} updated.");

            _confirmActionCompare = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 36, "ConfirmActionCompare"),
                "ConfirmAction with moduleId:{ModuleId} compared.");

            _confirmActionCompareInfo = LoggerMessage.Define<List<ConfirmActionCompare>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 37, "ConfirmActionCompareInfo"),
                "ConfirmAction with {@ConfirmActionCompare} compared.");

            _updateSubscriptionApiPrice = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 38, "UpdateSubscriptionApiPrice"),
                "SubscriptionApiPrice with id:{SubscriptionApiPriceId} updated.");

            _updatedSubscriptionApiPriceInfo = LoggerMessage.Define<SubscriptionApiPrice>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 39, "UpdatedSubscriptionApiPriceInfo"),
                "SubscriptionApiPrice with {@UpdatedSubApiPrice} updated.");

            _addSubscriptionApiPrice = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 40, "AddSubscriptionApiPrice"),
                "SubscriptionApiPrice with id:{SubscriptionApiPriceId} added.");

            _addedSubscriptionApiPriceInfo = LoggerMessage.Define<SubscriptionApiPrice>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 41, "AddedSubscriptionApiPriceInfo"),
                "SubscriptionApiPrice with {@AddedSubApiPrice} added");

            _updateSubscriptionApiRule = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 42, "UpdateSubscriptionApiRule"),
                "SubscriptionApiRules with subscriptionApiId:{SubscriptionApiId} updated.");

            _updatedSubscriptionApiRuleInfo = LoggerMessage.Define<List<SubscriptionApiRuleUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 43, "UpdatedSubscriptionApiRuleInfo"),
                "SubscriptionApiRules with {@UpdatedSubApiRule} updated.");

            _addSubscription = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 44, "AddSubscription"),
                "Subscription with id:{SubscriptionId} added.");

            _addedSubscriptionInfo = LoggerMessage.Define<Subscription>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 45, "AddedSubscriptionInfo"),
                "Subscription with {@AddedSubscription} added.");

            _updateSubscription = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 46, "UpdateSubscription"),
                "Subscription with id:{SubscriptionId} updated.");

            _updatedSubscriptionInfo = LoggerMessage.Define<Subscription>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 47, "UpdatedSubscriptionInfo"),
                "Subscription with {@UpdatedSubscription} updated.");

            _updateSubscriptionApi = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 48, "UpdateSubscriptionApi"),
                "SubscriptionApis with subscriptionId:{SubscriptionId} updated.");

            _updatedSubscriptionApiInfo = LoggerMessage.Define<List<SubscriptionApiUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 49, "UpdatedSubscriptionApiInfo"),
                "SubscriptionApis with {@UpdatedSubscriptionApi} updated.");

            _addedSubscriptionApiInfo = LoggerMessage.Define<List<SubscriptionApiAddModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 50, "AddedSubscriptionApiInfo"),
                "SubscriptionApis with {@AddedSubscriptionApi} Added.");

            _updateSubscriptionEndpoints = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 51, "UpdateSubscriptionEndpoints"),
                "SubscriptionEndpoints with subscriptionId:{SubscriptionId} updated.");

            _updatedSubscriptionEndpointsInfo = LoggerMessage.Define<List<SubscriptionEndpointUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 52, "UpdatedSubscriptionEndpointsInfo"),
                "SubscriptionEndpoints with {@UpdatedSubEndpoint} updated.");

            _addedSubscriptionEndpointsInfo = LoggerMessage.Define<List<SubscriptionEndpointAddModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 53, "AddedSubscriptionEndpointsInfo"),
                "SubscriptionEndpoints with {@AddedSubEndpoint} added.");

            _deleteSubscription = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 54, "DeleteSubscription"),
                "Subscription with id:{SubscriptionId} deleted.");

            _updateSubIpLimitation = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 55, "UpdateSubIpLimitation"),
                "SubscriptionIpLimitations with subscriptionId:{SubscriptionId} updated.");

            _updatedSubIpLimitationInfo = LoggerMessage.Define<List<SubscriptionIpLimitationUpdateModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 56, "UpdatedSubIpLimitationInfo"),
                "SubscriptionIpLimitations with {@UpdatedSubIpLimitations} updated");

            _addedSubIpLimitationInfo = LoggerMessage.Define<List<SubscriptionIpLimitationAddModel>>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 57, "AddedSubIpLimitationInfo"),
                "SubscriptionIpLimitations with {@AddedSubIpLimitations} added");

            _addInvoice = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 58, "AddInvoice"),
                "Invoice with id:{InvoiceId} added.");

            _addedInvoiceInfo = LoggerMessage.Define<Invoice>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 59, "AddedInvoiceInfo"),
                "Invoice with {@AddedInvoiceInfo} added");

            _changeInvoiceState = LoggerMessage.Define<int, InvoiceState>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 60, "ChangeInvoiceState"),
                "Invoice with id:{InvoiceId},state:{State} updated.");

            _deleteSubscriptionApiPrice = LoggerMessage.Define<int>(
              LogLevel.Debug,
              new EventId(_prefixEventId + 61, "DeleteSubscriptionApiPrice"),
              "SubscriptionApiPrice with id:{SubscriptionApiPriceId} deleted.");

            _updateSubscriptionGroupRule = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 62, "UpdateSubscriptionGroupRule"),
                "SubscriptionGroupRule with subscriptionId:{SubscriptionId} updated.");

            _updateSubscriptionGroupRuleInfo = LoggerMessage.Define<int, UpdateSubscriptionGroupRulesCommand>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 63, "UpdateSubscriptionGroupRuleInfo"),
                "SubscriptionGroupRuleInfo with subscriptionId:{SubscriptionId}, updateSubscriptionGroupRulesCommand:{UpdateSubscriptionGroupRulesCommand} updated.");
            _addMediator = LoggerMessage.Define<Guid>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 64, "AddMediatorEdiator"),
                "add Mediator with id:{MediatorId}. ");

            _updateMediator = LoggerMessage.Define<Guid>(
                  LogLevel.Debug,
                  new EventId(_prefixEventId + 65, "UpdateMediatorEdiator"),
                  "update Mediator with id:{MediatorId}.");
            _deleteMediator = LoggerMessage.Define<Guid>(
                 LogLevel.Debug,
                 new EventId(_prefixEventId + 66, "DeleteMediatorEdiator"),
                 " delete Mediator with id:{MediatorId}. ");

            _addEndpoint = LoggerMessage.Define<Guid>(
                  LogLevel.Debug,
                  new EventId(_prefixEventId + 67, "AddEndpointEdiator"),
                  "E add Endpoint with id:{EndpointId}.");

            _updateEndpoint = LoggerMessage.Define<Guid>(
                  LogLevel.Debug,
                  new EventId(_prefixEventId + 68, "UpdateEndpointEdiator"),
                  "update Endpoint with id:{EndpointId}.");
            _deleteEndpoint = LoggerMessage.Define<Guid>(
                 LogLevel.Debug,
                 new EventId(_prefixEventId + 69, "DeleteEndpointEdiator"),
                 " delete Endpoint with id:{EndpointId}.");

            _updateBankBin = LoggerMessage.Define<Guid>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 70, "UpdateBankBin"),
                "BankBin with id:{BankBinId} updated.");


            _addBankBin = LoggerMessage.Define<Guid>(
               LogLevel.Debug,
               new EventId(_prefixEventId + 71, "AddBankBin"),
               "BankBin with id:{bankBinId} added. ");

            _deleteBankBin = LoggerMessage.Define<Guid>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 72, "DeleteBankBin"),
                "BankBin with id:{BankBinId} deleted.");

            _deleteSubscriptionEndPoint = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 73, "DeleteSubscriptionEndPoint"),
                "SubscriptionEndpoint with id:{SubscriptionEndPointId} deleted.");


        }

        public static void CreateAccount(this ILogger logger, string userName)
        {
            _createAccount(logger, userName, null);
        }
        public static void ChangeUserRole(this ILogger logger, string userId)
        {
            _changeUserRole(logger, userId, null);
        }
        public static void AddedUserRoleInfo(this ILogger logger, IEnumerable<string> roles, string userId)
        {
            _addedUserRoleInfo(logger, roles, userId, null);
        }
        public static void DeleteAccount(this ILogger logger, string accountId)
        {
            _deleteAccount(logger, accountId, null);
        }
        public static void ResetPassword(this ILogger logger, string userId)
        {
            _resetPassword(logger, userId, null);
        }
        public static void UpdateAccount(this ILogger logger, string accountId)
        {
            _updateAccount(logger, accountId, null);
        }
        public static void UpdatedAccountInfo(this ILogger logger, User user)
        {
            _updatedAccountInfo(logger, user, null);
        }
        public static void UpdateCurrentAccount(this ILogger logger, string accountId)
        {
            _updateCurrentAccount(logger, accountId, null);
        }
        public static void UpdatedCurrentAccountInfo(this ILogger logger, User user)
        {
            _updatedCurrentAccountInfo(logger, user, null);
        }
        public static void UpdateClient(this ILogger logger, int clientId)
        {
            _updateClient(logger, clientId, null);
        }
        public static void UpdatedClientInfo(this ILogger logger, Client client)
        {
            _updatedClientInfo(logger, client, null);
        }
        public static void DeleteClient(this ILogger logger, int clientId)
        {
            _deleteClient(logger, clientId, null);
        }
        public static void DeleteCustomer(this ILogger logger, int customerId)
        {
            _deleteCustomer(logger, customerId, null);
        }
        public static void AddCustomer(this ILogger logger, int customerId)
        {
            _addCustomer(logger, customerId, null);
        }
        public static void UpdateCustomer(this ILogger logger, int customerId)
        {
            _updateCustomer(logger, customerId, null);
        }
        public static void AddedCustomerInfo(this ILogger logger, Customer customer)
        {
            _addedCustomerInfo(logger, customer, null);
        }
        public static void UpdatedCustomerInfo(this ILogger logger, Customer customer)
        {
            _updatedCustomerInfo(logger, customer, null);
        }
        public static void UpdateCustomerClients(this ILogger logger, int customerId)
        {
            _updateCustomerClients(logger, customerId, null);
        }
        public static void UpdatedCustomerClientsInfo(this ILogger logger, List<ClientUpdateModel> clients)
        {
            _updatedCustomerClientsInfo(logger, clients, null);
        }
        public static void UpdateSoapModuleApiReplaceItem(this ILogger logger, int moduleApiId)
        {
            _updateSoapModuleApiReplaceItem(logger, moduleApiId, null);
        }
        public static void UpdatedSoapModuleApiReplaceItemInfo(this ILogger logger, List<SoapModuleApiReplaceItemUpdateModel> updatedSoapModuleApiReplaceItems)
        {
            _updatedSoapModuleApiReplaceItemInfo(logger, updatedSoapModuleApiReplaceItems, null);
        }
        public static void DeleteModuleEndpoint(this ILogger logger, int moduleEndpointId)
        {
            _deleteModuleEndpoint(logger, moduleEndpointId, null);
        }
        public static void UpdatedModuleEndpointInfo(this ILogger logger, ModuleEndpointUpdateModel moduleEndpointUpdateModel)
        {
            _updatedModuleEndpointInfo(logger, moduleEndpointUpdateModel, null);
        }
        public static void UpdateModuleEndpoint(this ILogger logger, int moduleEndpointId)
        {
            _updateModuleEndpoint(logger, moduleEndpointId, null);
        }
        public static void AddModuleEndpoint(this ILogger logger, int moduleId)
        {
            _addModuleEndpoint(logger, moduleId, null);
        }
        public static void AddedModuleEndpointInfo(this ILogger logger, ModuleEndPoint moduleEndPoint)
        {
            _addedModuleEndpointInfo(logger, moduleEndPoint, null);
        }
        public static void UpdateModuleHeader(this ILogger logger, int moduleId)
        {
            _updateModuleHeader(logger, moduleId, null);
        }
        public static void UpdatedModuleHeaderInfo(this ILogger logger, IEnumerable<StaticHeaderUpdateModel> staticHeaders, IEnumerable<TransformHeaderUpdateModel> transformHeaders, IEnumerable<SystemHeaderUpdateModel> systemHeaders)
        {
            _updatedModuleHeaderInfo(logger, staticHeaders, transformHeaders, systemHeaders, null);
        }
        public static void AddModule(this ILogger logger, int moduleId)
        {
            _addModule(logger, moduleId, null);
        }
        public static void AddedModuleInfo(this ILogger logger, Module module)
        {
            _addedModuleInfo(logger, module, null);
        }
        public static void AddMediator(this ILogger logger, Guid mediatorId, Exception ex)
        {
            _addMediator(logger, mediatorId, ex);
        }
        public static void UpdateMediator(this ILogger logger, Guid mediatorId, Exception ex)
        {
            _updateMediator(logger, mediatorId, ex);
        }
        public static void DeleteMediator(this ILogger logger, Guid mediatorId, Exception ex)
        {
            _deleteMediator(logger, mediatorId, ex);
        }
        public static void AddMediatorRegex(this ILogger logger, Guid mediatorRexesId, Exception ex)
        {
            _addMediatorRegex(logger, mediatorRexesId, ex);
        }
        public static void UpdateMediatorRegex(this ILogger logger, Guid mediatorRexesId, Exception ex)
        {
            _updateMediatorRegex(logger, mediatorRexesId, ex);
        }
        public static void DeleteMediatorRegex(this ILogger logger, Guid mediatorRexesId, Exception ex)
        {
            _deleteMediatorRegex(logger, mediatorRexesId, ex);
        }
        public static void AddRegexRoll(this ILogger logger, Guid regexRollId, Exception ex)
        {
            _addRegexRoll(logger, regexRollId, ex);
        }
        public static void UpdateRegexRoll(this ILogger logger, Guid regexRollId, Exception ex)
        {
            _updateRegexRoll(logger, regexRollId, ex);
        }
        public static void DeleteRegexRoll(this ILogger logger, Guid regexRollId, Exception ex)
        {
            _deleteRegexRoll(logger, regexRollId, ex);
        }
        public static void AddEndpoint(this ILogger logger, Guid endpointId, Exception ex)
        {
            _addEndpoint(logger, endpointId, ex);
        }
        public static void UpdateEndpoint(this ILogger logger, Guid endpointId, Exception ex)
        {
            _updateEndpoint(logger, endpointId, ex);
        }
        public static void DeleteEndpoint(this ILogger logger, Guid endpointId, Exception ex)
        {
            _deleteEndpoint(logger, endpointId, ex);
        }
        public static void AddApiStep(this ILogger logger, Guid apiStepId, Exception ex)
        {
            _addApiStep(logger, apiStepId, ex);
        }
        public static void UpdateApiStep(this ILogger logger, Guid apiStepId, Exception ex)
        {
            _updateApiStep(logger, apiStepId, ex);
        }
        public static void DeleteApiStep(this ILogger logger, Guid apiStepId, Exception ex)
        {
            _deleteApiStep(logger, apiStepId, ex);
        }
        public static void AddedMediatorInfo(this ILogger logger, Mediator mediator)
        {
            _addedMediatorInfo(logger, mediator, null);
        }
        public static void UpdateModule(this ILogger logger, int moduleId)
        {
            _updateModule(logger, moduleId, null);
        }
        public static void UpdatedModuleInfo(this ILogger logger, Module module)
        {
            _updatedModuleInfo(logger, module, null);
        }
        public static void DeleteModule(this ILogger logger, int moduleId)
        {
            _deleteModule(logger, moduleId, null);
        }
        public static void UpdateModuleApi(this ILogger logger, int moduleId)
        {
            _updateModuleApi(logger, moduleId, null);
        }
        public static void UpdatedModuleApiInfo(this ILogger logger, List<ModuleApiUpdateModel> moduleApis)
        {
            _updatedModuleApiInfo(logger, moduleApis, null);
        }
        public static void ConfirmActionCompare(this ILogger logger, int moduleId)
        {
            _confirmActionCompare(logger, moduleId, null);
        }
        public static void ConfirmActionCompareInfo(this ILogger logger, List<ConfirmActionCompare> confirmActionCompars)
        {
            _confirmActionCompareInfo(logger, confirmActionCompars, null);
        }
        public static void UpdateSubscriptionApiPrice(this ILogger logger, int subscriptionApiPriceId)
        {
            _updateSubscriptionApiPrice(logger, subscriptionApiPriceId, null);
        }
        public static void UpdatedSubscriptionApiPriceInfo(this ILogger logger, SubscriptionApiPrice subscriptionApiPrice)
        {
            _updatedSubscriptionApiPriceInfo(logger, subscriptionApiPrice, null);
        }
        public static void AddSubscriptionApiPrice(this ILogger logger, int subscriptionApiPriceId)
        {
            _addSubscriptionApiPrice(logger, subscriptionApiPriceId, null);
        }
        public static void AddedSubscriptionApiPriceInfo(this ILogger logger, SubscriptionApiPrice subscriptionApiPrice)
        {
            _addedSubscriptionApiPriceInfo(logger, subscriptionApiPrice, null);
        }
        public static void DeleteSubscriptionApiPrice(this ILogger logger, int subscriptionApiPriceId)
        {
            _deleteSubscriptionApiPrice(logger, subscriptionApiPriceId, null);
        }
        public static void UpdateSubscriptionApiRule(this ILogger logger, int subscriptionApiId)
        {
            _updateSubscriptionApiRule(logger, subscriptionApiId, null);
        }
        public static void UpdatedSubscriptionApiRuleInfo(this ILogger logger, List<SubscriptionApiRuleUpdateModel> subscriptionApiRules)
        {
            _updatedSubscriptionApiRuleInfo(logger, subscriptionApiRules, null);
        }
        public static void AddSubscription(this ILogger logger, int subscriptionId)
        {
            _addSubscription(logger, subscriptionId, null);
        }
        public static void AddedSubscriptionInfo(this ILogger logger, Subscription subscription)
        {
            _addedSubscriptionInfo(logger, subscription, null);
        }
        public static void UpdateSubscription(this ILogger logger, int subscriptionId)
        {
            _updateSubscription(logger, subscriptionId, null);
        }
        public static void UpdatedSubscriptionInfo(this ILogger logger, Subscription subscription)
        {
            _updatedSubscriptionInfo(logger, subscription, null);
        }
        public static void UpdateSubscriptionApi(this ILogger logger, int subscriptionId)
        {
            _updateSubscriptionApi(logger, subscriptionId, null);
        }
        public static void AddedSubscriptionApiInfo(this ILogger logger, List<SubscriptionApiAddModel> subscriptionApis)
        {
            _addedSubscriptionApiInfo(logger, subscriptionApis, null);
        }
        public static void UpdatedSubscriptionApiInfo(this ILogger logger, List<SubscriptionApiUpdateModel> subscriptionApis)
        {
            _updatedSubscriptionApiInfo(logger, subscriptionApis, null);
        }
        public static void UpdateSubscriptionEndpoints(this ILogger logger, int subscriptionId)
        {
            _updateSubscriptionEndpoints(logger, subscriptionId, null);
        }
        public static void AddedSubscriptionEndpointsInfo(this ILogger logger, List<SubscriptionEndpointAddModel> subscriptionEndpoints)
        {
            _addedSubscriptionEndpointsInfo(logger, subscriptionEndpoints, null);
        }
        public static void UpdatedSubscriptionEndpointsInfo(this ILogger logger, List<SubscriptionEndpointUpdateModel> subscriptionEndpoints)
        {
            _updatedSubscriptionEndpointsInfo(logger, subscriptionEndpoints, null);
        }
        public static void DeleteSubscription(this ILogger logger, int subscriptionId)
        {
            _deleteSubscription(logger, subscriptionId, null);
        }
        public static void UpdateSubIpLimitation(this ILogger logger, int subscriptionId)
        {
            _updateSubIpLimitation(logger, subscriptionId, null);
        }
        public static void AddedSubIpLimitationInfo(this ILogger logger, List<SubscriptionIpLimitationAddModel> subIpLimitations)
        {
            _addedSubIpLimitationInfo(logger, subIpLimitations, null);
        }
        public static void UpdatedSubIpLimitationInfo(this ILogger logger, List<SubscriptionIpLimitationUpdateModel> subIpLimitations)
        {
            _updatedSubIpLimitationInfo(logger, subIpLimitations, null);
        }
        public static void AddInvoice(this ILogger logger, int invoiceId)
        {
            _addInvoice(logger, invoiceId, null);
        }
        public static void AddedInvoiceInfo(this ILogger logger, Invoice invoice)
        {
            _addedInvoiceInfo(logger, invoice, null);
        }
        public static void ChangeInvoiceState(this ILogger logger, int invoiceId, InvoiceState invoiceState)
        {
            _changeInvoiceState(logger, invoiceId, invoiceState, null);
        }

        public static void UpdateSubscriptionGroupRule(this ILogger logger, int subscriptionApiId)
        {
            _updateSubscriptionGroupRule(logger, subscriptionApiId, null);
        }

        public static void UpdateSubscriptionGroupRuleInfo(this ILogger logger, int subscriptionApiId, UpdateSubscriptionGroupRulesCommand updateSubscriptionGroupRulesCommand)
        {
            _updateSubscriptionGroupRuleInfo(logger, subscriptionApiId, updateSubscriptionGroupRulesCommand, null);
        }
        public static void UpdateBankBin(this ILogger logger, Guid bankBinId)
        {
            _updateBankBin(logger, bankBinId, null);
        }

        public static void AddBankBin(this ILogger logger, Guid bankBinId)
        {
            _addBankBin(logger, bankBinId, null);
        }
        public static void DeleteBankBin(this ILogger logger, Guid bankBinId)
        {
            _deleteBankBin(logger, bankBinId, null);
        }

        public static void DeleteSubscriptionEndPoint(this ILogger logger, int subscriptionEndPointId)
        {
            _deleteSubscriptionEndPoint(logger, subscriptionEndPointId, null);
        }

    }
}
