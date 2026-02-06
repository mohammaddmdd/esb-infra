using Mediator.Ex.Inquiry.TransactionById.Models.Commands;

namespace Mediator.Ex.Inquiry.TransactionById.Models
{
    public class OutputRequest
    {
        public static string CreateSqlCommandRequest()
        {
            return
            @$"Declare @TransactionKindStep nvarchar(1000),@EsbRes nvarchar(max),@state int ,@RequestDateTime datetime2(7)
            Select	@TransactionKindStep = TransactionKindStep,@EsbRes=ResponseBody,@state=state,@RequestDateTime=RequestDateTime From [Transaction].Transactions Where TransactionId = @TransactionId 
            If @TransactionKindStep = 'BillPayment' 
            { BillPaymentCommand.Create() }
            Else If @TransactionKindStep = 'ThirdPartyPayment' 
            {ThirdPartyPaymentCommand.Create() }
            Else If @TransactionKindStep = 'ChargeTopupPayment' 
            {ChargeTopupPaymentCommand.Create() }            
            Else If @TransactionKindStep Like '%Satna,FinalizePromissory%' 
            { FinalizePromissoryCommand.Create() }
            Else If @TransactionKindStep = 'SayahFollowCode' 
            { GetFollowCdCommand.Create() }
            Else If @TransactionKindStep = 'ComprehensiveChargePayment' 
            { ChargingCommand.Create() }
            Else If @TransactionKindStep = 'ComprehensiveBillPayment' 
            { BillChargeCommand.Create() }
            Else 
            Select	@TransactionId as TransactionId,@RequestDateTime as RequestDateTime,@state as State,@EsbRes  as ResponseBody
            ";
        }
                
        public static string CreateOracleCommandRequest()
        {
            return $"select * from table(transaction.TransactionInquiry(:TransactionId))";           
        }
    }
}
