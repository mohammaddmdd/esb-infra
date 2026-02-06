using Mediator.Core.CreateToGrantLoan.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.CreateToGrantLoan.Helpers
{
    public class Validations
    {
        public static async Task ValidateRequest(ClientModel client, IRequestManager requestManager, InputRequestModel request)
        {
            int rsCode;
            string paramName;
            if (IsBadRequest(request, client, out rsCode, out paramName))
            {
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                if (rsCode == 1038)
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = paramName, ParamPath = paramName } });
                else
                    throw new MediatorException(message.FaMessage, message.RsCode);
            }
        }
        public static bool IsBadRequest(InputRequestModel request, ClientModel client, out int rscode, out string paramName)
        {
            rscode = 1038;
            paramName = "";

            if ((request.PeriodAmount?.Count != request.PeriodInterest?.Count) ||
                (request.PeriodAmount?.Count != request.PeriodDate?.Count))
            {
                paramName = "PeriodAmount";
                return true;
            }

            var manualId = request.ManualId.Split('-');
            var transactionId = request.TransactionId.Split('-');

            if (manualId.Length == 2 && !client.OrganizationCodes.Contains(manualId[0]))
            {
                rscode = 1862;
                return true;
            }

            if (request.Guarantor?.Count > 0 && request.GuaranteePercent?.Count == 0)
            {
                rscode = 1596;
                return true;
            }

            if (request.GuaranteePercent?.Count > 0 && request.GuaranteePercent?.Any(x => x < 0 || x > 100) == true)
            {
                paramName = "GuaranteePercent";
                return true;
            }
            if (manualId?.Length != 2)
            {
                paramName = "ManualId";
                return true;
            }
            if (transactionId.Length != 4)
            {
                paramName = "TransactionId";
                return true;
            }
            long resourceCodeResult;
            if (string.IsNullOrEmpty(request.ResourceCode) || !Int64.TryParse(request.ResourceCode, out resourceCodeResult))
            {
                paramName = "ResourceCode";
                return true;
            }

            if (request.PeriodIncomeAmount != null && request.PeriodIncomeAmount.Any())
            {
                foreach (var item in request.PeriodIncomeAmount)
                {
                    decimal periodIncomeAmount;
                    if (!decimal.TryParse(item, out periodIncomeAmount))
                    {
                        paramName = "PeriodIncomeAmount";
                        return true;
                    }
                }
            }
            if (request.PeriodIncomeIndex != null && request.PeriodIncomeIndex.Any())
            {
                foreach (var item in request.PeriodIncomeIndex)
                {
                    long periodIncomeIndex;
                    if (!Int64.TryParse(item, out periodIncomeIndex))
                    {
                        paramName = "PeriodIncomeIndex";
                        return true;
                    }
                }
            }
            if (request.IncomeInstallmentCount != null && request.IncomeInstallmentCount.Any())
            {
                foreach (var item in request.IncomeInstallmentCount)
                {
                    long incomeInstallmentCount;
                    if (!Int64.TryParse(item, out incomeInstallmentCount))
                    {
                        paramName = "IncomeInstallmentCount";
                        return true;
                    }
                }
            }
            if (request.IncomeRate != null && request.IncomeRate.Any())
            {
                foreach (var item in request.IncomeRate)
                {
                    decimal incomeRate;
                    if (!decimal.TryParse(item, out incomeRate))
                    {
                        paramName = "IncomeRate";
                        return true;
                    }
                }
            }
            if (request.NonCashIncomeAmount != null && request.NonCashIncomeAmount.Any())
            {
                foreach (var item in request.NonCashIncomeAmount)
                {
                    decimal nonCashIncomeAmount;
                    if (!decimal.TryParse(item, out nonCashIncomeAmount))
                    {
                        paramName = "NonCashIncomeAmount";
                        return true;
                    }
                }
            }
            return false;
        }
        public static async Task CheckTransactionIdFormat(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel request)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(request.TransactionId, dispatcherMessage.Client);
            if (!success)
                throw new MediatorException("InvalidTrx", rsCode);
        }
        public static void CheckPeriodDateList(InputRequestModel request)
        {
            if (request?.PeriodDate != null && request.PeriodDate.Any())
            {
                var installmentTables = new List<InstallmentTable>();
                foreach (var installmentTable in request.PeriodDate.Select(date => new InstallmentTable()
                {
                    PeriodAmount = request.PeriodAmount.FirstOrDefault(),
                    PeriodInterest = request.PeriodInterest.FirstOrDefault(),
                    PeriodDate = date
                }))
                {
                    request.PeriodAmount.RemoveAt(0);
                    request.PeriodInterest.RemoveAt(0);
                    installmentTables.Add(installmentTable);
                }

                installmentTables = installmentTables.OrderBy(x => DateTime.Parse(Convertor.GetGregorianDate(x.PeriodDate))).ToList();
                request.PeriodAmount = installmentTables.Select(x => x.PeriodAmount).ToList();
                request.PeriodInterest = installmentTables.Select(x => x.PeriodInterest).ToList();
                request.PeriodDate = installmentTables.Select(x => x.PeriodDate).ToList();
            }
        }
        public static void CheckAccessToken(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                var accessToken = dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault();
                dispatcherMessage.SetExtraValue("accessToken", accessToken);
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }
        }
    } 
}