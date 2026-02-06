using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using Mediator.Core.MainViewDepositTransaction.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.Core.MainViewDepositTransaction.Helpers
{
    public class CommonHelpers
    {
        public static void ValidateTransactionAmountRange(InputRequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.FromTransactionAmount) &&
                !string.IsNullOrEmpty(requestModel.ToTransactionAmount) &&
                decimal.Parse(requestModel.FromTransactionAmount) > decimal.Parse(requestModel.ToTransactionAmount))
                throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "FromTransactionAmount" } });
        }

        public static List<DepositTransactionLogs> Filter(IDispatcherMessage dispatcherMessage, List<DepositTransactionLogs> depositTransactionLogs)
        {
            var (fromTransactionAmount, toTransactionAmount) = GetAmountToFilters(dispatcherMessage);

            if (fromTransactionAmount != null)
            {
                foreach (var depositTransactionLog in depositTransactionLogs)
                    depositTransactionLog.Logs.DepositLogVO = depositTransactionLog.Logs.DepositLogVO
                        .Where(item => item.TransactionAmount >= fromTransactionAmount)
                        .ToList();

                depositTransactionLogs = depositTransactionLogs.Where(x => x.Logs.DepositLogVO.Any()).ToList();
            }

            if (toTransactionAmount != null && depositTransactionLogs.Any())
            {
                foreach (var depositTransactionLog in depositTransactionLogs)
                    depositTransactionLog.Logs.DepositLogVO = depositTransactionLog.Logs.DepositLogVO
                        .Where(item => item.TransactionAmount <= toTransactionAmount)
                        .ToList();

                depositTransactionLogs = depositTransactionLogs.Where(x => x.Logs.DepositLogVO.Any()).ToList();
            }

            return depositTransactionLogs;
        }

        public static (decimal? FromTransactionAmount, decimal? ToTransactionAmount) GetAmountToFilters(IDispatcherMessage dispatcherMessage)
        {
            decimal? fromTransactionAmount = null, toTransactionAmount = null;
            if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("FromTransactionAmount")))
                fromTransactionAmount = decimal.Parse(dispatcherMessage.GetExtraValue<string>("FromTransactionAmount"));

            if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("ToTransactionAmount")))
                toTransactionAmount = decimal.Parse(dispatcherMessage.GetExtraValue<string>("ToTransactionAmount"));

            return (fromTransactionAmount, toTransactionAmount);
        }

        public static bool CoreResponseNeedsFilter(DispatcherMessage dispatcherMessage)
        {
            return !string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("FromTransactionAmount")) ||
                   !string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("ToTransactionAmount"));
        }
    }
}
