using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Core.GetSatnaTransferList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                RequestModel requestModel = ExtractRequestModelFromDispatcherMessage(dispatcherMessage);

                if (IsBadRequest(requestModel))
                {
                    await SetEndPointResponseAsBadRequest(dispatcherMessage, requestManager);
                    return;
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = await BuildCoreRequest(requestModel, requestManager, dispatcherMessage);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await ExtractResponseModel(dispatcherMessage);

                dispatcherMessage.EndPointResponse = responseModel.RsCode == "SATNA_01"
                    ? await SetSuccessResult(requestManager, responseModel)
                    : await SetUnsuccessResult(requestManager);

                dispatcherMessage.SetExtraValue("GetSatnaTransferListResponse", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region private methods
        private async Task<string> BuildCoreRequest(RequestModel requestModel, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];

            return $@"
                    <list>
                    <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
                    <usecase pattern=""show-all-c2c-messages.txt"" subsystem=""satna"" name=""show-all-c2c-messages"">
                    <request no=""1""/>
                    <request no=""2"">
                    <parameter key=""firstResult"" value=""{requestModel.FirstResult ?? 0}"" type=""constant""/>
                    <parameter key=""maxResult"" value=""{requestModel.MaxResult}"" type=""constant""/>
                    <parameter key=""requestFromDate"" value=""{requestModel.RequestFromDate}"" type=""constant""/>
                    <parameter key=""requestToDate"" value=""{requestModel.RequestToDate}"" type=""constant""/>
                    <parameter key=""costFrom"" value=""{requestModel.CostFrom}"" type=""constant""/>
                    <parameter key=""costTo"" value=""{requestModel.CostTo}"" type=""constant""/>
                    <parameter key=""transactionNumber"" value=""{requestModel.TransactionNumber}"" type=""constant""/>
                    <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                    <parameter key=""branchCode"" value=""{requestModel.BranchCode}"" type=""constant""/>
                    {AddOptionalTag(requestModel)}
                    <parameter key=""statusId"" value=""select c.id from ConstantCategoryElement c where c.code='{requestModel.StatusId}'"" type=""query""/>
                    <rands value=""""/>
                    </request>
                    </usecase>
                    </usecases>
                    </list>";
        }

        private string AddOptionalTag(RequestModel requestModel)
        {
            var xmlRequest = new StringBuilder();
            if (!string.IsNullOrEmpty(requestModel.ReferenceNumber))
                xmlRequest.Append($@"<parameter key=""referenceNumber"" value=""{requestModel.ReferenceNumber}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(requestModel.DesIban))
                xmlRequest.Append($@"<parameter key=""destIban"" value=""{requestModel.DesIban}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(requestModel.ReceiverFirstName))
                xmlRequest.Append($@"<parameter key=""receiverFirstName"" value=""{requestModel.ReceiverFirstName.Trim()}"" type=""constant""/>
                                     <parameter key=""receiverLastName"" value=""{requestModel.ReceiverLastName.Trim()}"" type=""constant""/>");
            return xmlRequest.ToString();
        }

        private async Task SetEndPointResponseAsBadRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var message = await requestManager.GetResultMessageByRsCode(1038);
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }

        private RequestModel ExtractRequestModelFromDispatcherMessage(DispatcherMessage dispatcherMessage)
        {
            var satnaInquiryRequest = dispatcherMessage.GetExtraValue<string>("SatnaInquiryRequest");
            var requestModel = !string.IsNullOrEmpty(satnaInquiryRequest) ?
                satnaInquiryRequest.JsonDeserialize<RequestModel>() :
                dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            return requestModel;
        }

        private bool IsBadRequest(RequestModel requestModel)
        {
            try
            {
                if (!string.IsNullOrEmpty(requestModel.ReceiverFirstName) && string.IsNullOrEmpty(requestModel.ReceiverLastName) || !string.IsNullOrEmpty(requestModel.ReceiverLastName) && string.IsNullOrEmpty(requestModel.ReceiverFirstName))
                    return true;
                if (!string.IsNullOrEmpty(requestModel.RequestFromDate))
                    requestModel.RequestFromDate.ToGregorianDate();
                if (!string.IsNullOrEmpty(requestModel.RequestToDate))
                    requestModel.RequestToDate.ToGregorianDate();

                return false;
            }
            catch
            {
                return true;
            }
        }

        private async Task<C2CReturnVOs> ExtractResponseModel(DispatcherMessage dispatcherMessage)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            return await endPointResponse.XmlDeserialize<C2CReturnVOs>();
        }

        private async Task<string> SetSuccessResult(IRequestManager requestManager, C2CReturnVOs responseModel)
        {
            var message = await requestManager.GetResultMessageByRsCode(1);
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                responseModel.Count,
                ResultData = responseModel.C2CReturnVOList.C2CReturnVO.Select(x => new
                {
                    x.SenderReturnDepositNumber,
                    x.SenderCustomerNumber,
                    x.SenderName,
                    x.SenderLastName,
                    x.Cost,
                    x.RecieverName,
                    x.RecieverLastName,
                    x.DestBankName,
                    x.DestBranchName,
                    x.RecieverDepositNumber,
                    x.UserReferenceNumber,
                    x.CreationTime,
                    x.CreationDate,
                    x.UserName,
                    x.StatusCode,
                    x.StatusValue,
                    x.TransactionChannelType,
                    x.SenderIban
                })
            }.ToJson();
        }

        private async Task<string> SetUnsuccessResult(IRequestManager requestManager)
        {
            var message = await requestManager.GetResultMessageByRsCode(1122);
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
        #endregion
    }
}
