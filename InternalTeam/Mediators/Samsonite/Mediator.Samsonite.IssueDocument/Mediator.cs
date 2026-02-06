using Mediator.In.Samsonite.IssueDocument.Models;
using Mediator.In.Samsonite.IssueDocument.Models.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Samsonite.IssueDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();


                var token = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.OAUTH.GETTOKEN")?.JsonDeserialize<TokenResponseModel>();

                // acessToken from RequestHeader? 

                Validator.ValidateSourceAccount(request, dispatcherMessage);
                Validator.ValidateIsDebtor(request, dispatcherMessage);
                Validator.GeneralValidation(request);

                if (!string.IsNullOrEmpty(token?.ResultData.AccessToken))
                {

                    if (dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    {
                        dispatcherMessage.RequestHeaders.Remove("Authorization");
                        dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { "Bearer " + token.ResultData.AccessToken });
                        dispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { "Bearer " + token.ResultData.AccessToken });
                    }
                    else
                    {
                        dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { "Bearer " + token.ResultData.AccessToken });
                        dispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { "Bearer " + token.ResultData.AccessToken });

                    }
                }

                string branchCode;
                dispatcherMessage.StaticValues.TryGetValue("BranchCode", out var branch);
                if (!string.IsNullOrEmpty(branch))
                {
                    branchCode = branch;
                }
                else
                {
                    if (!string.IsNullOrEmpty(request.CurrentBranch))
                    {
                        branchCode = request.CurrentBranch;
                    }
                    else
                    {
                        branchCode = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                    }
                }


                var transactionResult = await dispatcherMessage.GetTransactionIdVer02();
                if (!transactionResult.IsSuccess)
                {
                    throw new MediatorException("CheckInputTrxOrBts", transactionResult.RsCode);
                }

                var issueTransactionDetails = new List<IssueTransactionDetail>();

                issueTransactionDetails.AddRange(request.DocumentItem.Select(item => new IssueTransactionDetail
                {
                    Amount = ((long)item.Amount),
                    AccountNumber = string.IsNullOrEmpty(item.AccountNumber) ? item.PersonnelCode : item.AccountNumber,
                    BranchCode = item.BranchCode,
                    DocumentItemType = item.DocumentItemType,
                    Comment = item.Comment,
                    IsDeptor = item.IsDeptor.ToSafeBool(),
                    BillNumber = item.BillNumber
                }));

                var issueTransaction = new IssueTransaction
                {
                    Amount = ((long)request.DocumentItem.Sum(i => i.Amount)),
                    SrcAccNo = "",
                    TransactionId = transactionResult.TransactionId,
                    ClientId = dispatcherMessage.ClientId,
                    BillSerialNumber = request.TransferBillNumber,
                    DestAccList = "",
                    IssueTransactionDetails = issueTransactionDetails,
                    Branch = branchCode,
                    MetaData =
                    new
                    {
                        token?.ResultData.AccessToken,
                    }.ToJson(),
                    TransferType = "SamsoniteIssueDocument"
                };
                dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(transactionResult.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));

                request.TransactionId = transactionResult.RequestTransactionId;


                var items = request.DocumentItem.Select(i => new Item()
                {
                    AccountNumber = i.AccountNumber,
                    Amount = (long)i.Amount,
                    BranchCode = i.BranchCode,
                    Comment = i.Comment,
                    CustomerNumbers = i.CustomerNumbers,
                    DocumentItemType = i.DocumentItemType,
                    IsDebtor = i.IsDeptor ?? i.IsDebtor.ToSafeBool(),
                    WithdrawalTool = i.WithdrawalTool,
                    SystemMetaData = i.SystemMetaData.AnyNotNull() ? i.SystemMetaData.ToDictionary(f => f.Key, f => f.Value) : null
                }).ToList();

                var output = new OutputRequestModel()
                {
                    BusinessCode = request.BusinessCode,
                    CauseTypeCode = request.CauseTypeCode,
                    DocumentTitle = request.DocumentTitle,
                    RequestId = transactionResult.RequestTransactionId,
                    TransferBillNumber = request.TransferBillNumber,
                    TransactionChannel = (int)Enum.Parse<TransactionChannel>(request.TransactionChannel.ToUpperInvariant(), true),
                    DocumentItem = items,
                    TerminalCode = request.TerminalCode,
                    TransactionType = request.TransactionType,
                    TransactionId = transactionResult.RequestTransactionId,
                    SystemMetaData = request.SystemMetaData.AnyNotNull() ? request.SystemMetaData.ToDictionary(f => f.Key, f => f.Value) : null,
                    BranchCode = branchCode,
                };

                dispatcherMessage.SecondaryBodyBytes = output.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";



            }
            catch (MediatorException)
            {

                throw;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (dispatcherMessage.IsSuccessStatusCode && string.IsNullOrEmpty(response.error))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    UpdateTransaction(transaction, transactionObject, message, response.TransactionCode,
                      response.error, response.status);
                    dispatcherMessage.EndPointResponse = new ResultDataModel
                    {
                        IsSuccess = message.RsCode == 1,
                        Transactiondate = response.Transactiondate,
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        TransactionId = transactionObject.TransactionId,
                        TransactionCode = response.TransactionCode,
                        DocumentNumber = response.DocumentNumber
                    }.ToJson();

                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("SamsonitePanel", response.status);
                    UpdateTransaction(transaction, transactionObject, message, response.TransactionCode,
                     response.error, response.status);

                    var transactionDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss");
                    dispatcherMessage.EndPointResponse = new ResultDataModel
                    {
                        IsSuccess = message.RsCode == 1,
                        Transactiondate = transactionDate,
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        TransactionId = transactionObject.TransactionId,
                    }.ToJson();


                }
            }
            catch (MediatorException)
            {

                throw;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledOutflowExc", ex);
                throw new MediatorException("UnhandeledOutflowExc", 0);
            }
        }

        public static void UpdateTransaction(Transaction transaction, IssueTransaction transactionObject,
              Message message, string transactionCode, string responseMessage, string responseRsCode)
        {
            transactionObject.ErrorCode = responseRsCode;
            transactionObject.Message = responseMessage?.Substring(0, 1000);
            transactionObject.TransactionCode = transactionCode;
            transaction.RsCode = message.RsCode;
            transactionObject.IsSuccess = message.RsCode == 1;
        }
    }
}
