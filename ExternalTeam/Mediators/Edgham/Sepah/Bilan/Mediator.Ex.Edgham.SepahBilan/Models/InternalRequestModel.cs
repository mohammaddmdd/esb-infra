using Mediator.Ex.Edgham.SepahBilan.Interface;
using System.Collections.Generic;

namespace Mediator.Ex.Edgham.SepahBilan.Models
{
    public class InternalRequest : IRequest
    {
        public List<InputBilan> Bilans { get; set; }

        public string BranchCode { get; set; }

        public string DateBilan { get; set; }

        public void Validate()
        {
        }
    }
}
