using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.Wallet.Inquiry.Models
{
    public class OutputRequest
    {
        public static string CreateOracleQuery(InputRequest inputRequest, TransactionKind? transactionKind)
        {
            var transType = transactionKind != null ? $"AND W.TRANSACTIONTYPE = :TransactionType" : string.Empty;
            var fromAmount = inputRequest.FromAmount != null ? $"AND W.AMOUNT >= :FromAmount" : string.Empty;
            var toAmount = inputRequest.ToAmount != null ? $"AND W.AMOUNT <= :ToAmount" : string.Empty;
            var fromDate = !string.IsNullOrWhiteSpace(inputRequest.FromDate) ? $"AND TRUNC(T.INSERTDATE) >= TO_DATE(:FromDate,'YYYY-MM-DD')" : string.Empty;
            var toDate = !string.IsNullOrWhiteSpace(inputRequest.ToDate) ? $"AND TRUNC(T.INSERTDATE) <= TO_DATE(:ToDate,'YYYY-MM-DD')" : string.Empty;
            var reqNo = !string.IsNullOrWhiteSpace(inputRequest.RequestNo) ? $"AND W.REQUESTNO = :RequestNo" : string.Empty;

            string walletTransaction;
            if (inputRequest.Number.HasValue && inputRequest.Number > 0)
                walletTransaction = $@"
                                        SELECT * FROM 
                                        (
                                            SELECT * FROM
                                            (
                                                SELECT                  
                                                        W.TRANSACTIONID,
                                                        W.WALLETACCOUNTNUMBER,
                                                        W.TARGETWALLETACCOUNTNO,
                                                        W.TRANSACTIONTYPE,
                                                        T.STATE AS TRANSACTIONSTATE,
                                                        W.AMOUNT,
                                                        T.INSERTDATE,
                                                        W.REQUESTNO,
                                                        W.DESCRIPTION,
                                                        W.MESSAGE                      
                                                FROM  TRANSACTION.WALLETTRANSACTIONS W 
                                                    INNER JOIN TRANSACTION.TRANSACTIONS T ON T.TRANSACTIONID = W.TRANSACTIONID 
                                                WHERE                      
                                                    W.WALLETACCOUNTNUMBER = :WalletAccountNumber
                                                    AND W.ID IN (
                                                    SELECT  MAX(WALLETTRANS.ID) AS MAXID 
                                                    FROM TRANSACTION.WALLETTRANSACTIONS WALLETTRANS
                                                    WHERE WALLETTRANS.WALLETACCOUNTNUMBER = :WalletAccountNumber
                                                    GROUP BY WALLETTRANS.TRANSACTIONID
                                                    )
                                                    {transType} {fromAmount} {toAmount} {fromDate} {toDate} {reqNo}
                                                ORDER BY t.InsertDate DESC
                                            ) WHERE ROWNUM <= {inputRequest.Number} 
                                        )  subQuery
                                        ORDER BY subQuery.InsertDate DESC offset ({inputRequest.PageIndex}-1) * {inputRequest.PageSize} rows fetch next {inputRequest.PageSize} rows only
                                    ";
            else
                walletTransaction =
                                    $@"
                                    SELECT                  
                                            W.TRANSACTIONID,
                                            W.WALLETACCOUNTNUMBER,
                                            W.TARGETWALLETACCOUNTNO,
                                            W.TRANSACTIONTYPE,
                                            T.STATE AS TRANSACTIONSTATE,
                                            W.AMOUNT,
                                            T.INSERTDATE,
                                            W.REQUESTNO,
                                            W.DESCRIPTION,
                                            W.MESSAGE                      
                                    FROM  TRANSACTION.WALLETTRANSACTIONS W 
                                        INNER JOIN TRANSACTION.TRANSACTIONS T ON T.TRANSACTIONID = W.TRANSACTIONID 
                                    WHERE                      
                                        W.WALLETACCOUNTNUMBER = :WalletAccountNumber
                                        AND W.ID IN (
                                        SELECT  MAX(WALLETTRANS.ID) AS MAXID 
                                        FROM TRANSACTION.WALLETTRANSACTIONS WALLETTRANS
                                        WHERE WALLETTRANS.WALLETACCOUNTNUMBER = :WalletAccountNumber
                                        GROUP BY WALLETTRANS.TRANSACTIONID
                                        ){transType} {fromAmount} {toAmount} {fromDate} {toDate} {reqNo} 
                                    ORDER BY t.InsertDate DESC offset ({inputRequest.PageIndex}-1) * {inputRequest.PageSize} rows fetch next {inputRequest.PageSize} rows only
                                    ";

            return walletTransaction;
        }

        public static string CreateSqlQuery(InputRequest inputRequest, TransactionKind? transactionKind)
        {
            var transType = transactionKind != null ? $"AND w.TransactionType = @transactionType" : string.Empty;
            var fromAmount = inputRequest.FromAmount != null ? $"AND w.Amount >= @fromAmount" : string.Empty;
            var toAmount = inputRequest.ToAmount != null ? $"AND w.Amount <= @toAmount" : string.Empty;
            var fromDate = !string.IsNullOrWhiteSpace(inputRequest.FromDate) ? $"AND t.InsertDate >= @fromDate" : string.Empty;
            var toDate = !string.IsNullOrWhiteSpace(inputRequest.ToDate) ? $"AND t.InsertDate <= @toDate" : string.Empty;
            var reqNo = !string.IsNullOrWhiteSpace(inputRequest.RequestNo) ? $"AND w.RequestNo = @requestNo" : string.Empty;

            string walletTransaction;
            if (inputRequest.Number.HasValue && inputRequest.Number > 0)
                walletTransaction =
                                    $@"SELECT * FROM ( SELECT TOP {inputRequest.Number} 
                                        w.TransactionId,
                                        w.WalletAccountNumber,
                                        w.TargetWalletAccountNo,
                                        w.TransactionType,
                                        t.State AS TransactionState,
                                        w.Amount,
                                        t.InsertDate,
                                        w.RequestNo,
                                        w.Description,
                                        w.Message 
                                    FROM  [Transaction].[WalletTransactions] w 
                                        INNER JOIN [Transaction].[Transactions] t on t.TransactionId = w.TransactionId 
                                    WHERE 
                                    w.WalletAccountNumber = @WalletAccountNumber 
                                        AND w.Id in (
                                        SELECT  MAX(walletTrans.Id) as maxId 
                                        FROM [Transaction].[WalletTransactions] walletTrans
                                        WHERE walletTrans.WalletAccountNumber = @WalletAccountNumber 
                                        GROUP BY walletTrans.TransactionId
                                        )                     
                                        {transType} {fromAmount} {toAmount} {fromDate} {toDate} {reqNo}
                                        ORDER BY t.InsertDate DESC
                                        ) AS subQuery
                                        ORDER BY subQuery.InsertDate DESC offset ({inputRequest.PageIndex}-1) * {inputRequest.PageSize} rows fetch next {inputRequest.PageSize} rows only
                                        ";
            else
                walletTransaction =
                                    $@"SELECT 
                                        w.TransactionId,
                                        w.WalletAccountNumber,
                                        w.TargetWalletAccountNo,
                                        w.TransactionType,
                                        t.State AS TransactionState,
                                        w.Amount,
                                        t.InsertDate,
                                        w.RequestNo,
                                        w.Description,
                                        w.Message 
                                    FROM  [Transaction].[WalletTransactions] w 
                                        INNER JOIN [Transaction].[Transactions] t on t.TransactionId = w.TransactionId 
                                    WHERE 
                                    w.WalletAccountNumber = @WalletAccountNumber 
                                        AND w.Id in (
                                        SELECT  MAX(walletTrans.Id) as maxId 
                                        FROM [Transaction].[WalletTransactions] walletTrans
                                        WHERE walletTrans.WalletAccountNumber = @WalletAccountNumber 
                                        GROUP BY walletTrans.TransactionId
                                        )                     
                                        {transType} {fromAmount} {toAmount} {fromDate} {toDate} {reqNo}                
                                        ORDER BY t.InsertDate DESC offset ({inputRequest.PageIndex}-1) * {inputRequest.PageSize} rows fetch next {inputRequest.PageSize} rows only
                 ";



            return walletTransaction;
        }
    }
}
