using Mediator.Cms.RequestAndIssueSecondaryCard.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.Cms.RequestAndIssueSecondaryCard.Helpers
{
    public static class CommonHelper
    {
        public static bool IsBadRequest(InputRequestModel model, out string paramName)
        {
            paramName = string.Empty;
            if (model.ApplyFeeDiscount && string.IsNullOrEmpty(model.DiscountCause.ToString()))
            {
                paramName = "DiscountCause";
                return true;
            }

            if (string.IsNullOrEmpty(model.DepositNumber) && model.PayType == PayType.WithdrawalDeposit)
            {
                paramName = "DepositNumber";
                return true;
            }

            if (string.IsNullOrEmpty(model.AppliedFeeAmount) && model.ApplyFeeDiscount)
            {
                paramName = "AppliedFeeAmount";
                return true;
            }

            if (model.DiscountCause == DiscountCause.Other && string.IsNullOrEmpty(model.DiscountDesc))
            {
                paramName = "DiscountDesc";
                return true;
            }

            return false;
        }
         public static async Task AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {

            var getTran = await dispatcherMessage.GetTransactionId();
            if (!getTran.IsSuccess)
            {
                throw new MediatorException("Check input TrxId", getTran.RsCode);
            }

            var issueCardDetails = new IssueSecondaryCard
            {
                TransactionId = getTran.TransactionId,
                CardNumber = requestItem.CardNumber,
                DepositNumber = requestItem.DepositNumber,
                DataKind = (int)TransactionKind.IssueSecondCard
            };
            dispatcherMessage.Transactions.Add(new Transaction<IssueSecondaryCard>(getTran.TransactionId, dispatcherMessage.ClientId, issueCardDetails, TransactionKind.IssueSecondCard));
        }
        public static async Task CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, EmbossFileResponseVO response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (IssueSecondaryCard)transaction.TransactionObject;

            if (message.RsCode == 1)
            {
                transObject.IsSuccess = true;
                transObject.Message = message.FaMessage;
                transObject.PersianName = response.PersianName;
                transObject.EnglishName = response.EnglishName;
                transObject.IssueDate = response.IssueDate;
                transObject.ExpireDate = response.ExpireDate;
                transObject.CustomerNumber = response.CifNO;
                transObject.NationalId = response.NationalId;
                transObject.CardGroupName = response.CardGroupName;
                transObject.DocNumbers = response.DocNumbers.ToJson();
                transObject.BranchCode = response.BranchCode;
                transObject.BranchName = response.BranchName;
                transObject.Crmno = response.CRMNO;
                transObject.MaknaCode = response.MaknaCode;
            }
            else
            {
                transObject.IsSuccess = false;
                transObject.Message = message.FaMessage;
            }
            transaction.RsCode = message.RsCode;
        }
    }
}
