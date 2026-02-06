using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction
{
    public interface IAppBuilder
    {
        IServiceProvider ApplicationServices { get; set; }

        //IFeatureCollection ServerFeatures { get; }

        IDictionary<string, object> Properties { get; }

        IAppBuilder Use(Func<EsbRequestDelegate, EsbRequestDelegate> middleware);

        IAppBuilder New();

        EsbRequestDelegate Build();
        EsbRequestDelegate RequestDelegate { get; }
    }
}