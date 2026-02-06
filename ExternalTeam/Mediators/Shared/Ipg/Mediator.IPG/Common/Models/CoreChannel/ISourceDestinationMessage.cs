using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.CoreChannel
{
    public interface ISourceDestinationMessage
    {
        List<SourceDestinationNumber> SourceDestinationNumberList();
    }
}
