using System.Collections.Generic;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public List<string> AccountNumbers { get; set; }

        public List<string> Ibans { get; set; }
    }
}
