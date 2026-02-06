using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Threading;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace Mediator.IntlMig.CustomerDepositsInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var getTran = await dispatcherMessage.GetTransactionId();
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);


            //var tid = Guid.NewGuid().ToString();
            var issueTransaction = new IssueTransaction
            {
                Amount = 22,
                IsSuccess = false,
                SrcAccNo = "1.10.100.2",
                TransactionId = getTran.TransactionId,
                ClientId = dispatcherMessage.ClientId,
                BillSerialNumber = "1000/C69ee943fc64a4681b2fb49656ff373d1/700",
                SecondaryBillSerialNumber = "C3109-E90afbb7d97944150a34d8b2e1d796309-2495",
                DestAccList = "[{\"DestinationAccount\":\"1.10.100.1\",\"DestinationAmount\":22}]",
            };

            dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (IssueTransaction)transaction.TransactionObject;

            transactionObject.DocNumber = "1-98-1-IRR-1515349";
            transactionObject.IsSuccess = true;
            transactionObject.TransactionCode = "0.0.0.0:8080$379_1583661314350_admin_10.20.11.112_100";
            transactionObject.ErrorCode = "DE_01";
            transactionObject.Message = "trust";
            transaction.RsCode = 1;

            var result = new
            {
                Message = "عمليات با موفقيت انجام شد",
                RsCode = 1,
                IsSuccess = true,
                ResultData = new
                {
                    customerNumber = "10415",
                    customerTitle = "مرضيه يزداني پور",
                    depositInfoVOs = new[]{ new
                        {
                            depositNumber = "201.26.10415.1",
                            mainCustomerNumber = "10415",
                            depositTitle = "سپرده حقيقي قرض الحسنه جاري-داراي اعتبار1 ريالی مرضيه يزداني پور",
                            depositTypeNumber = "26",
                            depositTypeTitle = "26",
                            customerRelationWithDepositPersian = "صاحب سپرده و امضاء",
                            customerRelationWithDepositEnglish = "depositOwnerAndSignerRelationType",
                            depositState = "partialAmountBlockState",
                            currencyName = "ريال",
                            currencySwiftCode = "IRR",
                            withdrawRight = "true"
                        }
                    }
                }
            }.ToJson();
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
