using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Fanap.IPG.Common.IPGApplication
{
    public interface IBankModel
    {
        int Bin { get; set; }
        string FaName { get; set; }
        string EnName { get; set; }
        string Name { get; }
    }

    public class BanksModel:IBankModel
    {
        public int Bin { get; set; }
        public string FaName { get; set; }
        public string EnName { get; set; }
        public string Name => Thread.CurrentThread.CurrentUICulture.ToString() == "fa-IR" ? FaName: EnName;
    }
}
