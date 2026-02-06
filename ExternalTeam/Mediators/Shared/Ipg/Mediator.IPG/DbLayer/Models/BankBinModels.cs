using System.Threading;

namespace Mediator.IPG.DbLayer.Models
{
    public class BankBin
    {
        public int Bin { get; set; }
        public string FaName { get; set; }
        public string EnName { get; set; }
        public string Name => Thread.CurrentThread.CurrentUICulture.ToString() == "fa-IR" ? FaName : EnName;
    }
}
