
namespace Mediator.SendSmsByDbRequest.Models
{
    public class MessageData
    {
        public string Body { get; set; }

        public long Cash { get; set; }

        public long AccountBalance { get; set; }        

        public static MessageData CreateSuccess(string body,long cashWithdrawal,long accountBalance)
        {
            return new MessageData
            {
                Body= body,
                Cash = cashWithdrawal,
                AccountBalance = accountBalance
            };
        }        
    }
}
