using System.Collections.Generic;
using Mediator.Ex.Edgham.SepahBilan.Models;

namespace Mediator.Ex.Edgham.SepahBilan.Interface
{
    public interface IRequest
    {
        List<InputBilan> Bilans { get; set; }
        string BranchCode { get; set; }
        string DateBilan { get; set; }
        void Validate();
    }
}
