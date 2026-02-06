using Mediator.In.CIF.TransferSepahAccount.Start.Helpers;
using Mediator.In.CIF.TransferSepahAccount.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Xml.Linq;

namespace Mediator.In.CIF.TransferSepahAccount.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var requeststr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
                var element = XElement.Load(stream);

                var confirmPassword = element.GetXmlPropValue("arg1");
                var sourceAccType = element.GetXmlPropValue("arg2");
                var sourceAccNum = element.GetXmlPropValue("arg3");
                var destAccType = element.GetXmlPropValue("arg4");
                var destAccNum = element.GetXmlPropValue("arg5");
                var actDate = element.GetXmlPropValue("arg6");
                var actTime = element.GetXmlPropValue("arg7");
                var amount = element.GetXmlPropValue("arg8").ToSafeLong();
                var specialNumber = element.GetXmlPropValue("arg10");

                Helper.InputValidation(dispatcherMessage, confirmPassword, sourceAccType, sourceAccNum, destAccType, destAccNum, actDate, actTime, amount);

                var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", amount);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var refNumber = await requestManager.GetRefNumber();
                var insertMappingResult = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                if (!insertMappingResult)
                    throw new MediatorException("Error in InsertTransactionMapping", 0);

                dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());

                var comment = $"انتقال وجه به مبلغ {amount} از {sourceAccNum.GetDocumentType().faName} {sourceAccNum} به {destAccNum.GetDocumentType().faName} {destAccNum}";

                var clientIp = new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp };
                var issueModel = new IssueDocumentRequestModel
                {
                    TransactionId = getTran.TransactionId,
                    DocumentTitle = comment,
                    TransferBillNumber = specialNumber,
                    DocumentItem = new List<DocumentItem>
                    {
                        new DocumentItem
                        {
                            IsDebtor = true,
                            DocumentItemType = sourceAccNum.GetDocumentType().docType,
                            AccountNumber = sourceAccNum,
                            Amount = amount,
                            Comment = comment,
                            SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                            SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxSrcToolId", Value = sourceAccNum } }
                        },
                        new DocumentItem
                        {
                            IsDebtor = false,
                            DocumentItemType = destAccNum.GetDocumentType().docType,
                            AccountNumber = destAccNum,
                            Amount = amount,
                            Comment = comment,
                            SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                            SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxDestToolId", Value = destAccNum } }
                        }
                    }
                };
                dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToSafeJson());
            }
            catch (MediatorException exception)
            {
                logger.LogWarning("InFlowException", exception);
                var message = await requestManager.GetResultMessageByRsCode(exception.RsCode);
                var transferMoneyReturnVo = new GeneralVO
                {
                    errorMessage = message.FaMessage,
                    rsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = Helper.GetBadResponseString(transferMoneyReturnVo);
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                var transferMoneyReturnVo = new GeneralVO
                {
                    errorMessage = "خطای داخلی سیستم بانکی",
                    rsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = Helper.GetBadResponseString(transferMoneyReturnVo);
            }
        }
    }
}
