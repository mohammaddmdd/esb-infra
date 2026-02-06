using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AchFileGenerator
{
    public static class Settings
    {
        public static Options Options { get; set; }
    }

    public class Options
    {
        public string[] NormalIbans { get; set; }
        public string[] RealTimeSettlementIbans { get; set; }
        public string[] BlockIbans { get; set; }
        public string[] PodNormalIbans { get; set; }
        public string[] PodRealTimeSettlementIbans { get; set; }
        public string[] PodBlockIbans { get; set; }
        public string[] PodCloseIbans { get;  set; }
        public string[] GateTypes { get;  set; }
        public string[] InvalidGateTypes { get;  set; }
        public string[] ClosedIbans { get;  set; }
        public string[] PspCodeRst { get;  set; }
        public string[] PspCodeNotRst { get;  set; }
        public string[] MerchantIds { get;  set; }
        public int Last8digitCounter { get; set; } = 0;
        public int Last5digitCounter { get; set; } = 0;
        public int Last4digitCounter { get; set; } = 0;
    }
}
