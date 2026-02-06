
namespace Mediator.In.Core.GroupPaymentInquiryTransaction.Commands
{
    public class Command
    {
        public static string CreateSqlCommandRequest()
        {
            return
            @$" Declare @State int 
if( Select count(TransactionId) from [Transaction].Transactions With (NOLOCK) Where TransactionId = @p_transactionId) > 0 
        begin
     Select   @State = [State]   From [Transaction].Transactions With (NOLOCK) Where TransactionId = @p_transactionId
            Select  @State as TransactionStatus   
                  ,[CustomerNumber]
                  ,[ProgressState]  
                  ,[LineCount]
                  ,ErrorCount
                  ,TotalAmount
                  ,[SourceDeposit]
                  ,[RefundDeposit] 
                  ,[DiscountPercent]
                  ,[SourceDepositCommission]
                  ,[Checksum]
                  ,[RecordErrorsList]
                  ,[TransactionId]
                  ,ThresholdAmount
                  ,[IsSuccess]
                  ,[RsCode]
                  ,[Message]
                  ,CreateDateTime as [DateTime]
            From [Transaction].GroupPaymentTransactions With (NOLOCK) Where TransactionId = @p_transactionId 
        end";

        }

        public static string CreateOracleCommandRequest()
        {

            return $@"SELECT tt.STATE as TransactionStatus, ProgressState ,CustomerNumber ,LineCount,ErrorCount,TotalAmount
                  ,SourceDeposit
                  ,RefundDeposit
                  ,DiscountPercent
                  ,SourceDepositCommission
                  ,Checksum
                  ,RecordErrorsList
                  ,tt.TransactionId
                  ,ThresholdAmount
                  ,gp.IsSuccess
                  ,gp.RsCode
                  ,gp.Message
                  ,CreateDateTime as DateTime
                    FROM  Transaction.GROUPPAYMENTTRANSACTIONS gp LEFT JOIN  Transaction.TRANSACTIONS tt ON tt.TRANSACTIONID = gp.TRANSACTIONID 
                    Where  tt.TransactionId = :p_transactionId";
        }

    }
}
