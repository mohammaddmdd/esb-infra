
namespace Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Models
{
    internal class CoreMessageModel
    {
        public string RsCode { get; set; }

        public string ErrorMessage { get; set; }

        public static CoreMessageModel Create(string rsCode, string errorMessage)
        {
            return new CoreMessageModel()
            {
                ErrorMessage = errorMessage,
                RsCode = rsCode
            };
        }
    }
}