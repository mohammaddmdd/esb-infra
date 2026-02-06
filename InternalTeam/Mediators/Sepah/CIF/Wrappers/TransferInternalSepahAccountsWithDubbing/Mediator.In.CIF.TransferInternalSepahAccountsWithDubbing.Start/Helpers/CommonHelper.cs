using Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.Start.Models;
using MySqlX.XDevAPI;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Text;
using System.Xml.Linq;


namespace Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.Start.Helpers
{
    public class CommonHelper
    {
        public static async Task SetIssueModle(DispatcherMessage dispatcherMessage, IRequestManager requestManager, GetTranasctionModel getTran, string sourceAccType, string sourceAccNum, string destAccNum, long amount)
        {
            var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", amount);
            var refNumber = await requestManager.GetRefNumber();

            var inserMapping = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
            if (!inserMapping)
                throw new MediatorException("Error in InsertTransactionMapping", 0);

            dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());
            var comment = $"انتقال وجه به مبلغ {amount} از {sourceAccNum.GetDocumentType().faName} {sourceAccNum} به {destAccNum.GetDocumentType().faName} {destAccNum}";
            var sourceAccount = !sourceAccNum.Contains("@") && sourceAccType.ToUpper() == "TOPIC" ? sourceAccNum + "@" + "CurrentBranch" : sourceAccNum;
            var documentItemType = sourceAccNum.GetDocumentType().docType;

            IssueDocumentRequestModel issueDoc = new IssueDocumentRequestModel
            {
                TransactionId = getTran.RequestTransactionId,
                SourceComment = comment,
                BillSerialNumber = transferMoneyBillNumber.billSerialNumber,
                SourceAccount = sourceAccount,
                SourceAmount = amount,
                TransactionKind = TransactionKind.TransferAccountToCard,
                DocumentItemType = documentItemType,
                DocumentItemTypeName = documentItemType.GetDocumentName(),
                DocumentTitle = comment,
                DocumentItem = new List<DocumentItem>
                {
                     new DocumentItem
                     {
                            IsDebtor = true,
                            AccountNumber = sourceAccNum,
                            Amount = amount,
                            DocumentItemType = documentItemType,
                            Comment = comment,
                            SystemMetaData = ProduceSystemMetadata(dispatcherMessage, sourceAccount, $"TrxSrcToolId"),
                     },
                     new DocumentItem
                     {
                            IsDebtor = false,
                            AccountNumber = destAccNum,
                            Amount = amount,
                            DocumentItemType = documentItemType,
                            Comment = comment,
                            SystemMetaData =  ProduceSystemMetadata(dispatcherMessage, destAccNum, $"TrxDestToolId"),
                     }
                }
            };

            if (issueDoc == null)
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage, message.RsCode.ToSafeString());
                dispatcherMessage.FlowState = false;
                return;
            }
            dispatcherMessage.SetExtraValue($"IssueModel", issueDoc.ToSafeJson());
        }

        private static List<Detail> ProduceSystemMetadata(DispatcherMessage dispatcherMessage, string Account, string toolId)
        {
            var clientIp = new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp };
            List<Detail> systemMetaData = new List<Detail>();
            systemMetaData = new List<Detail> { clientIp, new Detail { Key = toolId, Value = Account } };
            return systemMetaData;
        }

        public static async Task ValidateInput(IRequestManager requestManager, string orderId, string confirmPassword, string sourceAccType, string sourceAccNum, string destAccType, string destAccNum, string actDate, string actTime, long amount)
        {
            if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(sourceAccType) ||
                                string.IsNullOrEmpty(sourceAccNum) || string.IsNullOrEmpty(destAccType) || string.IsNullOrEmpty(destAccNum) ||
                                string.IsNullOrEmpty(actDate) || string.IsNullOrEmpty(actTime) || amount == 0)
                throw new MediatorException("Invalid Input", 1038);

            var sourceAccTypeCode = await requestManager.SepahAccountTypeMappings(sourceAccType);
            if (sourceAccType != "OTHER" && sourceAccTypeCode == "0")
                throw new MediatorException("Invalid AccountType", 1038);

            var destAccTypeCode = await requestManager.SepahAccountTypeMappings(destAccType);
            if (destAccType != "OTHER" && destAccTypeCode == "0")
                throw new MediatorException("Invalid AccountType", 1038);
        }

        public static void GetXmlArgs(DispatcherMessage dispatcherMessage, out string orderId, out string confirmPassword, out string sourceAccType, out string sourceAccNum, out string destAccType, out string destAccNum, out string actDate, out string actTime, out string specialNumber, out long amount)
        {
            var requestStr = dispatcherMessage.GetExtraValue<string>("MainRequest");
            var requestContent = string.IsNullOrWhiteSpace(requestStr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requestStr;

            var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
            var element = XElement.Load(stream);
            orderId = element.GetXmlPropValue("arg1");
            confirmPassword = element.GetXmlPropValue("arg2");
            sourceAccType = element.GetXmlPropValue("arg3");
            sourceAccNum = element.GetXmlPropValue("arg4");
            destAccType = element.GetXmlPropValue("arg5");
            destAccNum = element.GetXmlPropValue("arg6");
            actDate = element.GetXmlPropValue("arg7");
            actTime = element.GetXmlPropValue("arg8");
            var optionalDescription = element.GetXmlPropValue("arg10");
            specialNumber = element.GetXmlPropValue("arg11");
            amount = element.GetXmlPropValue("arg9").ToSafeLong();
        }

        public static string GetBadResponseString(string message, string rsCode)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                             <faultcode>ns0:Server</faultcode>
                             <faultstring>com.sepah.entities.model.GateException</faultstring>
                             <detail>
                                <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                   <description>{message}</description>
                                   <errorCode>{rsCode}</errorCode>
                                </ns0:GateException>
                             </detail>
                          </ns0:Fault>
                       </S:Body>
                    </S:Envelope>";
        }
    }
}