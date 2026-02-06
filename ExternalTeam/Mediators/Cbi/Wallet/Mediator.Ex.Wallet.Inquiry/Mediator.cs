using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Wallet.Inquiry.Shares;
using Mediator.Ex.Wallet.Inquiry.Models;
using Mediator.Ex.Wallet.Inquiry.Extensions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Wallet.Inquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var apiOptions = dispatcherMessage.ApiOptions;

                var validWalletTypes = apiOptions[MediatorConst.WalletType].SplitString(",").ToList();
                inputRequest.Validate(validWalletTypes);
                
                var transactionKind = inputRequest.WalletType.ToTransactionKind();

                string outputRequest;
                Dictionary<string, object> parameters;
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), apiOptions[MediatorConst.TrustDbKind]);

                if (dbKind == DbKind.Oracle)
                {
                    parameters = new Dictionary<string, object>() {
                         { $":{MediatorConst.WalletAccountNumber}", inputRequest.WalletAccountNumber } ,
                         { $":{MediatorConst.WalletTransactionType}", transactionKind },
                         { $":{MediatorConst.FromAmount}", inputRequest.FromAmount != null ?inputRequest.FromAmount.ToString() : string.Empty},
                         { $":{MediatorConst.ToAmount}", inputRequest.ToAmount != null ?inputRequest.ToAmount.ToString() : string.Empty},
                         { $":{MediatorConst.FromDate}",!string.IsNullOrWhiteSpace(inputRequest.FromDate)?inputRequest.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd","yyyy-MM-dd") :string.Empty },
                         { $":{MediatorConst.ToDate}",!string.IsNullOrWhiteSpace(inputRequest.ToDate)?inputRequest.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd","yyyy-MM-dd") :string.Empty  },
                         { $":{MediatorConst.Number}", inputRequest.Number },
                         { $":{MediatorConst.RequestNo}", inputRequest.RequestNo }
                    };

                    outputRequest = OutputRequest.CreateOracleQuery(inputRequest, transactionKind);
                }
                else
                {
                    parameters = new Dictionary<string, object>() {
                         { MediatorConst.WalletAccountNumber, inputRequest.WalletAccountNumber } ,
                         { MediatorConst.WalletTransactionType, transactionKind },
                         { MediatorConst.FromAmount, inputRequest.FromAmount != null ?inputRequest.FromAmount.ToString() : string.Empty},
                         { MediatorConst.ToAmount, inputRequest.ToAmount != null ?inputRequest.ToAmount.ToString() : string.Empty},
                         { MediatorConst.FromDate,!string.IsNullOrWhiteSpace(inputRequest.FromDate)?inputRequest.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd","yyyy-MM-dd") :string.Empty },
                         { MediatorConst.ToDate,!string.IsNullOrWhiteSpace(inputRequest.ToDate)?inputRequest.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd","yyyy-MM-dd") :string.Empty  },
                         { MediatorConst.Number, inputRequest.Number },
                         { MediatorConst.RequestNo, inputRequest.RequestNo }
                    };

                    outputRequest = OutputRequest.CreateSqlQuery(inputRequest, transactionKind);
                }

                dispatcherMessage.DbRequest = DbRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: apiOptions[MediatorConst.TrustConnectionName],
                 timeOut: apiOptions[MediatorConst.InquiryTrxTimeOutCommand].ToSafeInt(),
                 maxRetryCount: apiOptions[MediatorConst.InquiryTrxMaxRetryCountExecute].ToSafeInt(),
                 commandText: outputRequest,
                 parameters: parameters,
                 dbKind: dbKind,
                 commandOperator: DbCommandOperator.QueryAsync,
                 useSingletonConnection: apiOptions[MediatorConst.TrustConnectionIsSingleton].ToSafeBool()
                 );
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("WalletTransactionQueryResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>();

                var rscode = response != null && response.Any() ? RsCodeType.SuccessResult : RsCodeType.RecordNotFoundGeneral;

                message = await requestManager.GetResultMessageByRsCode((int)rscode);
                var result = Result.Create(message, response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
