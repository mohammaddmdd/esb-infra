namespace Mediator.In.Core.PersonalAccessible.Models
{
    public class CoreMessage
    {
        public string RsCode {get;set;}
        public string ErrorMessage { get; set; }
        public static CoreMessage Create(string rscode,string errorMessage)
        {
            return new CoreMessage()
            {
                ErrorMessage = errorMessage,
                RsCode = rscode
            };
        }
    }
}
