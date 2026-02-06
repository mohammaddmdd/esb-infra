using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Options
{
    public class WsdlSettingOptions
    {
        public string Path { get; set; }
        public string SoapAddress { get; set; }

        public void Set(WsdlSettingOptions wsdlSettingOptions)
        {
            Path = wsdlSettingOptions.Path;
            SoapAddress = wsdlSettingOptions.SoapAddress;
        }
    }
}
