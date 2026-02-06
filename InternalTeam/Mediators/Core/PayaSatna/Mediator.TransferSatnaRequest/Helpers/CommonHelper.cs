using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.TransferSatnaRequest.Helpers
{
    public static class CommonHelper
    {
        public static async Task<PersianDateTimeHelper> ValidateTransactionDate(this TransferSatnaRequest requestModel, bool isShaparakRequest, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            if (!requestModel.TransactionDate.IsPersianDateValid(out var transactiondate))
            {
                if (isShaparakRequest)
                {
                    await FillShaparakFailedModel(dispatcherMessage, requestManager, 1207);
                    return transactiondate;
                }

                dispatcherMessage.FlowState = false;
                throw new MediatorException("تاریخ تراکنش معتبر نیست", 1207);
            }

            if (!isShaparakRequest && PersianDateTimeHelper.ParsInt(transactiondate) !=
                   PersianDateTimeHelper.ParsInt(PersianDateTimeHelper.Now))
            {
                dispatcherMessage.FlowState = false;
                throw new MediatorException("تاریخ تراکنش باید تاریخ روز باشد", 1703);
            }

            return transactiondate;
        }

        private static async Task FillShaparakFailedModel(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var responseModel = new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.EnMessage
            }.ToJson();
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.SetExtraValue("SatnaTransactionResponse", responseModel);
        }
        public static string AddOptionalTag(bool? autoConfirmRequest)
        {
            if (autoConfirmRequest == null)
                return string.Empty;
            else
                return $@"<parameter type=""constant"" value=""{autoConfirmRequest}"" key=""autoConfirmRequest""/>";
        }

        public static void ValidateRequest(TransferSatnaRequest transferSatnaRequest)
        {
            if (transferSatnaRequest.IsAutoVerify == null && transferSatnaRequest.AutoConfirmRequest == null)
                transferSatnaRequest.IsAutoVerify = false;
                //throw new MediatorException("Invalid AutoConfirmRequest", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "AutoConfirmRequest" } });
        }
    }
}