namespace Mediator.Shaparak.GetAccountInfoLight.Calculate.Models
{
    public class InputRequest
    {
        public string Message { get; set; }
        public InputDetail ResultData { get; set; }
    }

    public class InputDetail
    {
        public AccountType AccountType { get; set; }
    }

    public class AccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
        public string TreeRoot { get; set; }
        public string Name { get; set; }
    }
}
