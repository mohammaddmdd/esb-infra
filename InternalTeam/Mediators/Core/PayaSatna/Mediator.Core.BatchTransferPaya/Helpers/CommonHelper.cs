using Mediator.Core.BatchTransferPaya.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Core.BatchTransferPaya.Helpers
{
    public class CommonHelper
    {
        public static async Task DecodeFileContent(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            dispatcherMessage.ApiOptions.TryGetValue("MaxPayaItemAllowed", out var maxPayaItemAllowed);
            if (!string.IsNullOrEmpty(maxPayaItemAllowed))
            {
                var payaItemCount = 0;
                int maxPayaItemAllowedCount = int.Parse(maxPayaItemAllowed);
                try
                {
                    byte[] data = Convert.FromBase64String(requestItem.FileContent);
                    string decodedString = data.ConvertToString();
                    payaItemCount = decodedString.Trim().Split(new string[] { "\n" }, StringSplitOptions.None).Length - 1;
                }
                catch
                {
                    throw new MediatorException("Error in decoding FileContent", 1038);
                }

                if (payaItemCount > maxPayaItemAllowedCount)
                    throw new MediatorException("Exceeded the allowed limit.", 15);
            }
        }
        public static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {

            var getTransaction = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
            if (!getTransaction.IsSuccess)
                throw new MediatorException("Check input TrxId or BTS", getTransaction.RsCode);

            var transactionObj = new FileTransaction
            {
                TransactionId = getTransaction.TransactionId,
                FileUniqueIdentifier = requestItem.FileUniqueIdentifier,
                TransferMoneyBillNumber = requestItem.TransferMoneyBillNumber
            };
            var transaction = new Transaction<FileTransaction>(getTransaction.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.PayaFile);
            dispatcherMessage.Transactions.Add(transaction);
            return getTransaction;
        }
        public static async Task CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, string coreRscode, ACHCreditTransferRegistrationVO response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (FileTransaction)transaction.TransactionObject;

            transObject.IsSuccess = message.RsCode == 1;
            transObject.TransactionCode = response?.TransactionCode;
            transObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transObject.ErrorCode = coreRscode;
        }
    }
}
