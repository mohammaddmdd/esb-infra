using Mediator.In.CIF.IssueDocument.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Xml.Linq;


namespace Mediator.In.CIF.IssueDocument.Start.Common
{
    public static class Helper
    {

        public static void GetXmlArgs(DispatcherMessage dispatcherMessage, out InputRequestModel model, out string billSerialNumber, out string sourceComment)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.CIF.TransferAccToCardWithDubbing"))
            {
                billSerialNumber = xmlElement.GetXmlPropValue("arg10");
                sourceComment = xmlElement.GetXmlPropValue("arg9");
                model = new InputRequestModel
                {
                    SourceAccount = xmlElement.GetXmlPropValue("arg4"),
                    DestinationCard = xmlElement.GetXmlPropValue("arg5"),
                    Amount = xmlElement.GetXmlPropValue("arg8")
                };
            }

            else
            {
                billSerialNumber = xmlElement.GetXmlPropValue("arg9");
                sourceComment = xmlElement.GetXmlPropValue("arg8");
                model = new InputRequestModel
                {
                    SourceAccount = xmlElement.GetXmlPropValue("arg3"),
                    DestinationCard = xmlElement.GetXmlPropValue("arg4"),
                    Amount = xmlElement.GetXmlPropValue("arg7"),
                };
            }
        }

        public static async Task CreateIssueModel(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            try
            {
                var getTran = await dispatcherMessage.GetTransactionId();
            if (!getTran.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            InputRequestModel issueDoc;
            string billSerialNumber, sourceComment;

            GetXmlArgs(dispatcherMessage, out issueDoc, out billSerialNumber, out sourceComment);

            (string billSerialNumber, string secondaryBillSerialNumber) transferMoneyBillNumber = await requestManager.GetBillSerialNumber(issueDoc.SourceAccount, billSerialNumber, issueDoc.Amount.ToSafeLong());
            transferMoneyBillNumber.secondaryBillSerialNumber = (string.IsNullOrWhiteSpace(billSerialNumber) ? transferMoneyBillNumber.secondaryBillSerialNumber : billSerialNumber);

            if (string.IsNullOrWhiteSpace(transferMoneyBillNumber.billSerialNumber))
            {
                var message = await requestManager.GetResultMessageByRsCode(33);
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            var destinationAccountNumber = dispatcherMessage.GetExtraValue<string>("AccountNumber");
            var documentItemType = string.IsNullOrWhiteSpace(issueDoc.DocumentItemType) ? issueDoc.SourceAccount.GetDocumentType().docType : issueDoc.DocumentItemType.ToUpper();

            issueDoc = new InputRequestModel
            {
                    TransactionId = getTran.TransactionId,
                SourceComment = sourceComment,
                BillSerialNumber = billSerialNumber,
                SourceAccount = !issueDoc.SourceAccount.Contains("@") && issueDoc.DocumentItemType == "TOPIC" ? issueDoc.SourceAccount + "@" + issueDoc.BranchCode : issueDoc.SourceAccount,
                SourceAmount = long.Parse(issueDoc.Amount),
                DocumentItemType = documentItemType,
                DocumentItemTypeName = documentItemType.GetDocumentName(),
                DocumentTitle = "انتقال وجه از حساب سپه به حساب کارت پیش فرض",
                DocumentItem = new List<DocumentItem>
                    {
                     new DocumentItem
                        {
                            IsDebtor = true,
                            AccountNumber = issueDoc.SourceAccount,
                            Amount = long.Parse(issueDoc.Amount),
                            DocumentItemType = documentItemType,
                            Comment = $@"برداشت وجه از {documentItemType.GetDocumentName()} به شماره {issueDoc.SourceAccount} به  مبلغ {issueDoc.Amount:N0} جهت انتقال وجه ",
                            SystemMetaData = new List<Detail>
                            {
                                new Detail { Key = "secondaryBillSerialNumber", Value = transferMoneyBillNumber.Item2 },
                                new Detail { Key = "gateType", Value = "ESB" },
                                new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp},
                                new Detail { Key = "TrxSrcToolId", Value = issueDoc.SourceAccount}
                            },
                        },
                        new DocumentItem
                        {
                            IsDebtor = false,
                            AccountNumber = destinationAccountNumber,
                            Amount = long.Parse(issueDoc.Amount),
                            DocumentItemType = documentItemType,
                            Comment =  $@"برداشت وجه از {documentItemType.GetDocumentName()} به شماره {issueDoc.SourceAccount} به مبلغ {issueDoc.Amount:N0}ريال و واریز به {issueDoc.DocumentItemTypeName} به شماره {destinationAccountNumber} به مبلغ {issueDoc.Amount:N0}ريال جهت انتقال وجه ",
                            SystemMetaData = new List<Detail>
                            {
                                new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp},
                                new Detail { Key = "TrxDestToolId", Value = destinationAccountNumber}
                            },
                        },
                    }
            };

            if (issueDoc == null)
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            dispatcherMessage.SetExtraValue($"IssueModel", issueDoc.ToSafeJson());
        }
            catch (MediatorException mex)
            {
                throw mex;
            }
        }


        public static string FillFailedResponse(string message)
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
                                                 <errorCode>UNSUCCESSFUL</errorCode>
                                              </ns0:GateException>
                                           </detail>
                                        </ns0:Fault>
                                     </S:Body>";
        }
    }
}