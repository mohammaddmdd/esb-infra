using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Fanap.IPG.Common.IPGApplication
{
    public interface ICoreModuleModel
    {
        int Id { get; set; }
        string Name { get; set; }
        string XML { get; set; }
        int Type { get; set; }
        List<string> ArrayProps { get; set; }
    }

    public class CoreModuleModel : ICoreModuleModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string XML { get; set; }
        public int Type { get; set; }
        public List<string> ArrayProps { get; set; }
    }
}
