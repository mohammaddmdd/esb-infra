using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business
{
    public class FlagOptions
    {
        public string PrivateKeyPath { get; private set; }
        public string XmlPrivateKey { get; set; }

        public void Set(FlagOptions flagOptions)
        {
            PrivateKeyPath = flagOptions.PrivateKeyPath;
            XmlPrivateKey = flagOptions.XmlPrivateKey;
        }

    }
}