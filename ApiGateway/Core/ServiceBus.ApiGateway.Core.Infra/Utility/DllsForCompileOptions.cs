using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.Utility
{
    public class DllsForCompileOptions
    {
        public string DllsForCompilePath { get; set; }
        public Dictionary<string, AssemblyAndFile> AssemblyAndFiles { get; set; }
    }

    public class AssemblyAndFile
    {
        public string AssemblyName { get; set; }
        public string FileName { get; set; }

    }
}
