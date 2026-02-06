using System.Collections.Generic;
using Mediator.Ex.Edgham.KosarBilan.Models;

namespace Mediator.Ex.Edgham.KosarBilan.Interface
{
    public interface IRequest
    {
        string Ip { get; set; }
        List<InputBilan> Bilans { get; set; }
        string BranchCode { get; set; }
        string DateBilan { get; set; }
        void Validate();
    }
}
