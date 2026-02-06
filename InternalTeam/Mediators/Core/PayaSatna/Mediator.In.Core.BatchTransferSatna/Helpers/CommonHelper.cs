using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using Mediator.In.Core.BatchTransferSatna.Models;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.BatchTransferSatna.Helpers
{
    public class CommonHelper
    {
        public static async Task CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, string coreRscode, RegisterGroupC2CMessageServiceVO response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (FileTransaction)transaction.TransactionObject;

            transObject.IsSuccess = message.RsCode == 1;
            transObject.TransactionCode = response?.TransactionCode;

            transObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transObject.ErrorCode = coreRscode;
        }

        public static async Task DecodeFileContent(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            dispatcherMessage.ApiOptions.TryGetValue("MaxSatnaItemAllowed", out var maxSatnaItemAllowed);
            if (!string.IsNullOrEmpty(maxSatnaItemAllowed))
            {
                var SatnaItemCount = 0;
                int maxSatnaItemAllowedCount = int.Parse(maxSatnaItemAllowed);
                try
                {
                    byte[] data = Convert.FromBase64String(requestItem.FileContent);
                    string decodedString = data.ConvertToString();
                    SatnaItemCount = decodedString.Trim().Split(new string[] { "\n" }, StringSplitOptions.None).Length - 1;
                }
                catch
                {
                    throw new MediatorException("Error in decoding FileContent", 1038);
                }

                if (SatnaItemCount > maxSatnaItemAllowedCount)
                    throw new MediatorException("Exceeded the allowed limit.", 15);
            }
        }
        public static async Task AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTS", getTran.RsCode);
            dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(requestItem, dispatcherMessage, getTran.RequestTransactionId);

            var transactionObj = new FileTransaction
            {
                TransactionId = getTran.TransactionId,
                FileUniqueIdentifier = requestItem.FileUniqueIdentifier,
                SenderDepositNumber = requestItem.SenderDepositNumber,
                SenderCustomerNumber = requestItem.SenderCustomerNumber,
            };
            var transaction = new Transaction<FileTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.SatnaFile);
            dispatcherMessage.Transactions.Add(transaction);
        }

    }
}
