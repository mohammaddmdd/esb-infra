using Mediator.Core.CreateToGrantLoan.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.CreateToGrantLoan.Helpers
{
    public class Convertor
    {
        public static string GetGregorianDate(string shamsiDate)
        {
            var splitedShamsiDate = shamsiDate.Split('/');
            System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
            DateTime dt = new DateTime(splitedShamsiDate[0].ToSafeInt(), splitedShamsiDate[1].ToSafeInt(), splitedShamsiDate[2].ToSafeInt(), pc);
            return dt.ToShortDateString();
        }
        public static CorePropertiesModel GetCoreProperties(DispatcherMessage dispatcherMessage, string clientApiKey, ILogger logger)
        {
            var getResult = dispatcherMessage.ApiOptions.TryGetValue("Client-CoreUsecaseRunnerCongifMappingCreateToGrantLoan", out var coreConfigList);
            CorePropertiesModel coreProperties = new CorePropertiesModel();
            if (getResult && !string.IsNullOrEmpty(coreConfigList))
            {
                try
                {
                    var clientConfigres = coreConfigList.Replace("\\", "")?.JsonDeserialize<List<ConfigModel>>();
                    if (clientConfigres.Any(x => x.ApiKey == clientApiKey))
                    {
                        var clientConfig = clientConfigres.First(x => x.ApiKey == clientApiKey);
                        coreProperties.UserName = clientConfig.Username;
                        coreProperties.Password = clientConfig.Password;
                        coreProperties.CurrentBranch = clientConfig.Branch;
                        return coreProperties;
                    }
                    else
                    {
                        coreProperties.UserName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                        coreProperties.Password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                        coreProperties.CurrentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                        return coreProperties;
                    }
                }
                catch (JsonSerializationException jsonex)
                {
                    logger.LogError(jsonex, "BadClientMappingConfigValue");
                    throw new MediatorException("BadClientMappingConfigValue", 0);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "UnhandeledExc");
                    throw new MediatorException("UnhandeledExc", 0);

                }
            }
            else
            {
                logger.LogDebug(@$"ConfigNotExistsOrEmpty ");

                coreProperties.UserName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                coreProperties.Password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                coreProperties.CurrentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                return coreProperties;
            }
        }
        public static CheckListItemsModel CheckListItems(InputRequestModel request)
        {
            CheckListItemsModel checkListItemsResult = new CheckListItemsModel();
            checkListItemsResult.InstallmentCount = request.InstallmentCount.HasValue ? request.InstallmentCount.ToString() : "";
            checkListItemsResult.InstallmentPeriod = request.InstallmentPeriod.HasValue ? request.InstallmentPeriod.ToString() : "";
            checkListItemsResult.PeriodDate = request.PeriodDate != null && request.PeriodDate.Any() ? request.PeriodDate.GetCoreCollectionFormat() : "";
            checkListItemsResult.PeriodInterest = request.PeriodInterest != null && request.PeriodInterest.Any() ? request.PeriodInterest.GetCoreCollectionFormat() : "";
            checkListItemsResult.PeriodAmount = request.PeriodAmount != null && request.PeriodAmount.Any() ? request.PeriodAmount.GetCoreCollectionFormat() : "";
            checkListItemsResult.Guarantor = request.Guarantor != null && request.Guarantor.Any() ? request.Guarantor.GetCoreCollectionFormat() : "";
            checkListItemsResult.GuaranteePercent = request.GuaranteePercent != null && request.GuaranteePercent.Any() ? request.GuaranteePercent.GetCoreCollectionFormat() : "";
            checkListItemsResult.AssuranceSerial = request.AssuranceSerial != null && request.AssuranceSerial.Any() ? request.AssuranceSerial.GetCoreCollectionFormat() : "";
            checkListItemsResult.AssuranceUsedCost = request.AssuranceUsedCost != null && request.AssuranceUsedCost.Any() ? request.AssuranceUsedCost.GetCoreCollectionFormat() : "";
            checkListItemsResult.PeriodIncomeAmount = request.PeriodIncomeAmount != null && request.PeriodIncomeAmount.Any() ? request.PeriodIncomeAmount.GetCoreCollectionFormat() : "";
            checkListItemsResult.PeriodIncomeIndex = request.PeriodIncomeIndex != null && request.PeriodIncomeIndex.Any() ? request.PeriodIncomeIndex.GetCoreCollectionFormat() : "";
            checkListItemsResult.IncomeInstallmentCount = request.IncomeInstallmentCount != null && request.IncomeInstallmentCount.Any() ? request.IncomeInstallmentCount.GetCoreCollectionFormat() : "";
            checkListItemsResult.IncomeRate = request.IncomeRate != null && request.IncomeRate.Any() ? request.IncomeRate.GetCoreCollectionFormat() : "";
            checkListItemsResult.NonCashIncomeAmount = request.NonCashIncomeAmount != null && request.NonCashIncomeAmount.Any() ? request.NonCashIncomeAmount.GetCoreCollectionFormat() : "";
            return checkListItemsResult;

        }
    }
}