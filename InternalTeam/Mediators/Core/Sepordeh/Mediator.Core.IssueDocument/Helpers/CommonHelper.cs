using Mediator.Core.IssueDocument.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Microsoft.Extensions.Logging;

namespace Mediator.Core.IssueDocument.Helpers
{
    public static class CommonHelper
    {
        public static void ValidateSourceAccount(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var sourceAccountAndPersonnelCodeList = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any() ?
                            inputRequestModel.DocumentItem.Where(a => a.IsDeptor == true).SelectMany(a => new List<string> { a.PersonnelCode, a.AccountNumber }).ToList() :
                            new List<string> { inputRequestModel.PersonnelCode, inputRequestModel.SourceAccount };

            var validAccounts = dispatcherMessage.ValidAccounts.Split(',');

            if (!string.IsNullOrWhiteSpace(dispatcherMessage.ValidAccounts) && validAccounts.Any()
                && !sourceAccountAndPersonnelCodeList.Where(x => !string.IsNullOrEmpty(x)).All(item => validAccounts.Any(a => a == item)))
                throw new MediatorException("Forbiden SourceAccount", 2122);
        }
        public static void ValidateIsDebtor(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            if (inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any())
            {
                foreach (var documentItem in inputRequestModel.DocumentItem)
                {
                    if (documentItem.IsDebtor == null && documentItem.IsDeptor == null)
                    {
                        throw new MediatorException("InvalidPersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "IsDebtor" } });
                    }
                    if (documentItem.IsDebtor != null && documentItem.IsDeptor == null)
                    {
                        documentItem.IsDeptor = documentItem.IsDebtor.Value;
                    }
                }
            }
        }

        public static TransferMoneyBillNumber MakeBillSerialNumber()
        {
            int GetStringCheckSum(string input)
            {
                return input.Sum(c => c - 48);
            }

            var randomUniqueValue = Guid.NewGuid().ToString().Replace("-", string.Empty);
            var uniqueValue = $"{SystemSettings.RequestManagerOptions.CompanyInitial}{randomUniqueValue}";
            var checkSumValue = GetStringCheckSum(SystemSettings.RequestManagerOptions.CompanyCode + uniqueValue);
            var billSerialNumber = $"{SystemSettings.RequestManagerOptions.CompanyCode}/{uniqueValue}/{checkSumValue}";
            return new TransferMoneyBillNumber { BillSerialNumber = billSerialNumber, SecondaryBillSerialNumber = billSerialNumber };
        }

        public static bool IsTransactionWithEsbUser(InputRequestModel inputRequestModel)
        {
            return string.IsNullOrEmpty(inputRequestModel.UserName) || string.IsNullOrEmpty(inputRequestModel.Password) ||
                   string.IsNullOrEmpty(inputRequestModel.CurrentBranch) || string.IsNullOrEmpty(inputRequestModel.Client);
        }
        public static bool IsTransactionWithTokenAndUserName(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var getResult = dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out var token); 
            return !string.IsNullOrEmpty(inputRequestModel.UserName) && string.IsNullOrEmpty(inputRequestModel.Password) &&
                   !string.IsNullOrEmpty(inputRequestModel.BranchCode)  && getResult && !string.IsNullOrEmpty(token.FirstOrDefault());
        }

        public static string CheckAndGetAccessToken(ILogger logger, DispatcherMessage dispatcherMessage)
        {
            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }

            return accessToken;
        }

        public static string GetAsyncTrackerId(DispatcherMessage dispatcherMessage)
        {
            string asyncTrackerId = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].First();
            
            return asyncTrackerId;
        }

        public static string GetCIFBadResponse(string message)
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
                           </S:Body>
                        </S:Envelope>";
        }

        public static async Task CifException(int rsCode, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            dispatcherMessage.FlowState = false;
        }

        public static void UpdateTransaction(Transaction transaction, IssueTransaction transactionObject,
           Message message, string transactionCode, string responseMessage, string responseRsCode)
        {
            transactionObject.ErrorCode = responseRsCode;
            transactionObject.Message = responseMessage;
            transactionObject.TransactionCode = transactionCode;
            transaction.RsCode = message.RsCode;
            transactionObject.IsSuccess = message.RsCode == 1;
        }

        public static void MapIsdeptorToIsDebtor(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any())
            {
                foreach (var item in inputRequestModel.DocumentItem)
                {
                    if (item.IsDebtor == null)
                        item.IsDebtor = item.IsDeptor;
                }
            }
        }
    }
}