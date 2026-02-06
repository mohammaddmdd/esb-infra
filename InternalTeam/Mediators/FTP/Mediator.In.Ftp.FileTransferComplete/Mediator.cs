using Mediator.In.Ftp.FileTransferComplete.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Ftp.FileTransferComplete
{
    /// <summary>
    /// Depricated Mediator !!!!
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var fileExtension = dispatcherMessage.ApiOptions["Esb-In-CoreFtpFileExtensionName"];
                var filePath = dispatcherMessage.StaticValues["Esb-In-FtpSourceFilePath"];
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var ftpRequestModel = new FtpRequestModel
                {
                    ConnectionName = dispatcherMessage.StaticValues["Esb-In-FtpConnectionNameDownload"],
                    Path = $"{filePath.TrimEnd('/')}/{inputRequestModel.FileName}/{inputRequestModel.FileName}.{fileExtension}"
                };

                var fileSize = await requestManager.GetFileSizeFromFtp(ftpRequestModel);
                var transactionId = await CreateTransaction(dispatcherMessage, inputRequestModel, fileSize);
                CreateNotification(dispatcherMessage, inputRequestModel, transactionId);
                Message message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, transactionId);
                dispatcherMessage.AllowUpdateTranactionState = false;
            }
            catch (WebException exception)
            {
                var ftpWebResponse = (FtpWebResponse)exception.Response;
                if (ftpWebResponse.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    logger.MediatorOutFlowCatch("OutFlowWebException", exception);
                    throw new MediatorException("OutFlowWebException", 3364);
                }
                logger.MediatorOutFlowCatch("OutFlowWebException", exception);
                throw new MediatorException("OutFlowWebException", 0);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        #region PrivateMethods

        private async Task<string> CreateTransaction(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, long fileSize)
        {
            var transactionId = GenerateTransactionId(dispatcherMessage, inputRequestModel.FileName);
            var transaction = await dispatcherMessage.GetTransactionIdVer02(transactionId);
            if (!transaction.IsSuccess)
            {
                throw new MediatorException("Check input TrxId or BTM", transaction.RsCode);
            }

            var sourceFilePath = dispatcherMessage.StaticValues["Esb-In-FtpSourceFilePath"];
            var destinationFilePath = dispatcherMessage.StaticValues["Esb-In-FtpDestinationFilePath"];
            var groupPaymentTransaction = new GroupPaymentTransaction
            {
                TransactionId = transaction.TransactionId,
                //Checksum = inputRequestModel.Checksum,
                CustomerNumber = inputRequestModel.CustomerNumber,
                SourceDeposit = inputRequestModel.SourceDeposit,
                RefundDeposit = inputRequestModel.RefundDeposit,
                DiscountPercent = inputRequestModel.DiscountPercent,
                SourceDepositCommission = inputRequestModel.SourceDepositCommission,
                //FileSize = fileSize,
                SourceFilePath = sourceFilePath,
                //DestinationFilePath = destinationFilePath,

                //CallBackUrl = dispatcherMessage.RequestHeaders.ContainsKey("AsyncCallBackUrl") ?  dispatcherMessage.RequestHeaders["AsyncCallBackUrl"].FirstOrDefault().ToSafeString():null
            };

            dispatcherMessage.Transactions.Add(new Transaction<GroupPaymentTransaction>(transaction.TransactionId, dispatcherMessage.ClientId, groupPaymentTransaction, TransactionKind.GroupPaymentTransaction));
            return transactionId;
        }

        private void CreateNotification(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string transactionId)
        {
            //var transactionObj = new NotifTransaction
            //{
            //    Id = transactionId,
            //    Body = new { FileName= inputRequestModel.FileName, FromByte = 0, BufferSize = dispatcherMessage.ApiOptions["Esb-In-FTPBufferSize"].ToSafeInt() }.ToJson(),
            //    NotifKind = NotificationKind.GroupPaymentDownloadAndUploadFtp,
            //    RetryCount = 0
            //};
            //var notifObject = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification)
            //{
            //    RsCode = 1
            //};
            //dispatcherMessage.Transactions.Add(notifObject);
        }

        private string GenerateTransactionId(IDispatcherMessage dispatcherMessage, string fileName)
        {
            var code = 'C' + dispatcherMessage.ClientId.ToString();
            fileName = fileName.Replace("-", "").Replace("_", "").Replace(".", "").Replace(":", "");
            return $"{code}-{fileName}-{(code + fileName).GetStringCheckSum()}";
        }

        #endregion
    }
}
