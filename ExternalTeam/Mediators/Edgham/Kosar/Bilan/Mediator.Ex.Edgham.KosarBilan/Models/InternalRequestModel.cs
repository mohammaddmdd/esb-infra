using System.Collections.Generic;
using Mediator.Ex.Edgham.KosarBilan.Interface;

namespace Mediator.Ex.Edgham.KosarBilan.Models
{
    public class InternalRequest : IRequest
    {
        public string Ip { get; set; }

        public List<InputBilan> Bilans { get; set; }

        public string BranchCode { get; set; }

        public string DateBilan { get; set; }

        public void Validate()
        {
        }
    }
}
