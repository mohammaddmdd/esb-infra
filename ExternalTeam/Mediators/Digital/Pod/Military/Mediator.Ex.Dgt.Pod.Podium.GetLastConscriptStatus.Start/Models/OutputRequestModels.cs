namespace Mediator.Ex.Dgt.Pod.Podium.GetLastConscriptStatus.Start.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
            };
        }
    }
}
