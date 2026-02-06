using Mediator.In.Ftp.DownloadAndUpload.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Ftp.DownloadAndUpload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
               
                var ftpRequestModel = new FtpRequestModel
                {
                    ConnectionName = dispatcherMessage.StaticValues["Esb-In-FtpConnectionNameDownload"],
                    Path = inputRequestModel.SourcePath ,
                    FromByte = inputRequestModel.FromByte,
                    BufferSize = inputRequestModel.BufferSize,
                    AllowMaximumFileLength = inputRequestModel.BufferSize
                };

                var ftpResponseModel = await requestManager.ReadFileFromFtp(ftpRequestModel);

                string method;
                if (inputRequestModel.FromByte == 0)
                {
                    method = "DeleteAndUpload".ToUpper();
                }
                else
                {
                    method = WebRequestMethods.Ftp.AppendFile;
                }

                dispatcherMessage.FtpRequest = new FtpRequestModel
                {
                    ByteObject = ftpResponseModel.BodyBytes, 
                    Method = method,
                    ConnectionName = dispatcherMessage.StaticValues["Esb-In-FtpConnectionNameUpload"],
                    Path = inputRequestModel.DestinationPath,
                };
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var rsCode = dispatcherMessage.IsSuccessStatusCode ? 1 : 0;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", ResultModel.Create(message));
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
