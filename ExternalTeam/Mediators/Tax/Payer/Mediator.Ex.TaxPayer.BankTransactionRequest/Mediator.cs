using System;
using System.Data;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.TaxPayer.BankTransactionRequest.Shares;
using Mediator.Ex.TaxPayer.BankTransactionRequest.Models;
using Mediator.Ex.TaxPayer.BankTransactionRequest.Helpers;
using Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels;
using Dapper;

// ESBEX-2924
namespace Mediator.Ex.TaxPayer.BankTransactionRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var referenceNumber = Guid.NewGuid().ToString().Replace("-", "");
                var outputRequest = string.Empty;
                var dynamicParameters = new List<object>();
                var invalidData = dispatcherMessage.GetExtraValue<string>(MediatorConst.InvalidPackageData)?.JsonDeserialize<ResultDetail>();
                if (invalidData != null)
                {
                    var body = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    (outputRequest, dynamicParameters) = GenerateInvalidRequest(body, invalidData, referenceNumber);
                    var result = Result.CreateInvalidRequest(body, referenceNumber, invalidData);
                    dispatcherMessage.SetExtraValue(MediatorConst.BankReqResult, result.ToSafeJson());
                }
                else
                {
                    var inputRequest = dispatcherMessage.GetExtraValue<string>(MediatorConst.NationalCodesResult)?.JsonDeserialize<InputRequest>();
                    var result = Result.Create(inputRequest, referenceNumber);
                    (outputRequest, dynamicParameters) = GenerateRequest(inputRequest, referenceNumber, dispatcherMessage.RequestId);
                    dispatcherMessage.SetExtraValue(MediatorConst.BankReqResult, result.ToSafeJson());
                }
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DbKind));

                dispatcherMessage.DbRequest = DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                dbKind: dbKind,
                parameters: null,
                commandText: outputRequest,
                commandType: CommandType.Text,
                commandOperator: DbCommandOperator.ExecuteAsyncList,
                connectionName: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ConnectionName),
                timeOut: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TimeOutCommand).ToSafeInt(),
                maxRetryCount: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.MaxRetryCountExecute).ToSafeInt(),
                useSingletonConnection: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsSingleton).ToSafeBool(),
                paramList: dynamicParameters,
                dynamicParameters: null);

            }
            catch (MediatorException ex)
            {
                ex.RsCode = (int)TaxRsCodeType.UnknownError;
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)TaxRsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var result = dispatcherMessage.GetExtraValue<string>(MediatorConst.BankReqResult);

                    dispatcherMessage.EndPointResponse = result;
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
                else
                {
                    if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                        throw new MediatorException("TaxPayerServiceUnavailable", (int)TaxRsCodeType.UnauthorizedService);
                    else if (dispatcherMessage.StatusCode == HttpStatusCode.ServiceUnavailable)
                        throw new MediatorException("TaxPayerServiceUnavailable", (int)TaxRsCodeType.UnavailableService);
                    else
                        throw new MediatorException("TaxPayerResponseDbUnsuccessl", (int)TaxRsCodeType.UnknownError);
                }
            }
            catch (MediatorException ex)
            {
                ex.RsCode = (int)TaxRsCodeType.UnknownError;
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)TaxRsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private static (string outputRequest, List<object> dynamicParameters) GenerateRequest(InputRequest inputRequest, string referenceNumber, string rid)
        {
            var dynamicParams = PackageData.Create(inputRequest, referenceNumber, rid);

            var outputRequest = $@"BEGIN 
                                INSERT INTO TMS.PACKAGES(ID, REFERENCE_NUMBER, NATIONAL_ID, FROM_DATE, TO_DATE, NOTIFICATION_DATE, DUE_DATE, IDENTITY_NUMBER, PERSON_TYPE, REQUEST_ID, FULL_NAME, STATE, STATE_TEXT, MESSAGE, RS_CODE, IS_SUCCESS, TOTAL_COUNT, INSERT_DATE, LAST_UPDATE) 
                                VALUES (TMS.SEQ_PACKAGES.NEXTVAL, :REFERENCE_NUMBER, :NATIONAL_ID, :FROM_DATE, :TO_DATE, :NOTIFICATION_DATE, :DUE_DATE, :IDENTITY_NUMBER, :PERSON_TYPE, :REQUEST_ID, :FULL_NAME, :STATE, :STATE_TEXT, :MESSAGE, :RS_CODE, :IS_SUCCESS, :TOTAL_COUNT, :INSERT_DATE, :LAST_UPDATE); 
                                COMMIT; END;";

            return (outputRequest, dynamicParams);
        }

        private static (string outputRequest, List<object> dynamicParameters) GenerateInvalidRequest(InputRequest inputRequest, ResultDetail resultDetail, string referenceNumber)
        {

            var dbParams = PackageData.CreateInvalidPackage(inputRequest, resultDetail, referenceNumber);

            var outputRequest = $"BEGIN INSERT INTO TMS.INVALID_PACKAGES(ID,REFERENCE_NUMBER,NOTIFICATION_DATE,DUE_DATE,MESSAGE,MESSAGE_CODES,INSERT_DATE) VALUES(TMS.SEQ_INVALID_PACKAGES.NEXTVAL,:REFERENCE_NUMBER,:NOTIFICATION_DATE,:DUE_DATE,:MESSAGE,:MESSAGE_CODES,:INSERT_DATE); COMMIT;END;";

            return (outputRequest, dbParams);
        }

        #endregion
    }
}
