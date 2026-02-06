namespace Mediator.Siagh.InitOrder.Models
{
    public class PodInputRequest
    {
        public string Iban { get; set; }

        internal static PodInputRequest Set(string iban)
        {
            return new PodInputRequest()
            {
                Iban = iban                
            };
        }
    }
}

