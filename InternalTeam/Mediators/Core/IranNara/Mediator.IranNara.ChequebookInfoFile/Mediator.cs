using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.IranNara.ChequebookInfoFile
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var multipartObject = dispatcherMessage.MultipartContents.First().Value;
         
            if (Path.GetExtension(multipartObject.FileName) != ".json")
            {
                await FaieldResult(dispatcherMessage, requestManager, 1658);
            }
            else
            {
               
                bool deserializeFlag;
                try
                {
                    multipartObject.ContentString.JsonDeserialize<RequestModel>();
                    deserializeFlag = true;
                }
                catch (Exception ex)
                {
                    deserializeFlag = false;
                    logger.MediatorInFlowCatch(ex.Message, ex);
                }

                if (deserializeFlag)
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;

                    var badCharList=mediatorOptions["BadCharacters"].SplitString(",");

                    var ftpFlag = true;
                    
                    foreach (var item in badCharList)
                    {
                        if(multipartObject.ContentString.IndexOf(item)>0)
                        {
                            ftpFlag = false;
                            break;
                        }
                    }
                    if (ftpFlag)
                    {
                        ///Ftp request create send model
                        var ftpReq = new FtpSendModel(mediatorOptions, multipartObject.Content);

                        bool isSuccess = false;
                        try
                        {
                            isSuccess = FtpHelper.UploadFile(ftpReq);
                        }
                        catch (Exception ex)
                        {
                            logger.MediatorInFlowCatch(ex.Message, ex);
                        }
                        
                        //Check file is copy to ftp server 
                        if (isSuccess)
                        {
                            var getTran = await dispatcherMessage.GetTransactionId();
                            if (!getTran.IsSuccess)
                                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                            logger.MediatorInFlowData("Upload Success File In FTP.");
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();                            
                            dispatcherMessage.ContentType = "application/json";

                            var transactionObj = new NotifTransaction
                            {
                                Id= getTran.TransactionId,
                                Body= ftpReq.FileName,
                                NotifKind=NotificationKind.IranNaraChequebookInfoFile,
                                RetryCount=0
                            };

                            var transaction = new Transaction<NotifTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj,TransactionKind.Notification);
                            dispatcherMessage.Transactions.Add(transaction);
                        }
                        else
                        {
                            logger.MediatorInFlowData("Upload UnSuccess File In FTP.");
                            await FaieldResult(dispatcherMessage, requestManager, 0);
                        }                        
                    }
                    else
                    {
                        await FaieldResult(dispatcherMessage, requestManager, 1659);
                    }
                }
                else
                {
                    await FaieldResult(dispatcherMessage, requestManager, 1650);
                }
            }
        }
       

        private async Task FaieldResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
