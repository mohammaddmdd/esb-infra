

namespace Mediator.In.Core.DoPayment.Start.Commands
{
    
    public class Command
    {
        public static string CreateSqlCommandRequest()
        {
            return
                @$"Declare @State int
           if( Select count(TransactionId) from [Transaction].Transactions With (NOLOCK) Where TransactionId = @p_transactionId) > 0 
        begin
            Select   @State = [State]   From [Transaction].Transactions With (NOLOCK) Where TransactionId = @p_transactionId 
           If (@State = 1 OR @State = 5)  
            begin
              select ProgressState,CustomerNumber,SourceDeposit,RefundDeposit,@State as TransactionStatus,SourceDepositCommission,DiscountPercent,Billnumber,Description from [Transaction].[GroupPaymentTransactions] With (NOLOCK) where TransactionId = @p_transactionId 
            end
          else 
            select  @State as TransactionStatus  
        end";

        }

        public static string CreateOracleCommandRequest()
        {

            return $@"SELECT tt.STATE as TransactionStatus, ProgressState ,CustomerNumber ,SourceDeposit ,RefundDeposit ,SourceDepositCommission  , DiscountPercent,Billnumber,Description
                    FROM  Transaction.GROUPPAYMENTTRANSACTIONS gp LEFT JOIN  Transaction.TRANSACTIONS tt ON tt.TRANSACTIONID = gp.TRANSACTIONID 
                    Where  tt.TransactionId = :p_transactionId";
        }

    }
}
