

using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetTransactionInformation.Commands
{
    public class Command
    {
        public static string CreateSqlCommandRequest()
        {
            return
            @$"Declare @TransactionKindStep nvarchar(300) 
               Declare @State int
               Declare @ModuleApiId bigint
           if( Select count(TransactionId) from [Transaction].Transactions With (NOLOCK) Where TransactionId = @TransactionId) > 0 
        begin
            Select	@TransactionKindStep = TransactionKindStep , @State = [State],@ModuleApiId = ModuleApiId  From [Transaction].Transactions With (NOLOCK) Where TransactionId = @TransactionId 
           If @State = 1 or @State = 5
            begin
                   If @TransactionKindStep = 'IssueDocument'
                    { IssueDocumentCommand.Create() }
                    Else If @TransactionKindStep = 'Satna'
                    { SatnaCommand.Create() }
                    Else If @TransactionKindStep = 'Paya'
                    { PayaCommand.Create() }
                    Else if @TransactionKindStep = 'CompleteSettlement'
                    {CompleteSettlementCommand.Create()}
                    else
                    select @TransactionKindStep as TransactionKind,@State as TransactionStatus
            end
          else 
if  @TransactionKindStep = 'CompleteSettlement'
      SELECT toolcode as TransactionKind ,@State as TransactionStatus   from [Transaction].completesettlementtransactions where TransactionId = @TransactionId;
else
            select @TransactionKindStep as TransactionKind,@State as TransactionStatus  , @ModuleApiId as ModuleApiId

        end";

        }

        public static string CreateOracleCommandRequest()
        {
            return $"select * from table(transaction.GetTransactionInformation(:TransactionId))";
        }

    }
}
