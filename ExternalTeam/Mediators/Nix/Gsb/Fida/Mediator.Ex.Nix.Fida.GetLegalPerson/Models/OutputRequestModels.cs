using Mediator.Ex.Nix.Fida.GetLegalPerson.Shared;

namespace Mediator.Ex.Nix.Fida.GetLegalPerson.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;

            var output = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.Id))
                output.Add(MediatorConst.OutputId, inputRequest.Id);

            return output;
        }
    }
}
