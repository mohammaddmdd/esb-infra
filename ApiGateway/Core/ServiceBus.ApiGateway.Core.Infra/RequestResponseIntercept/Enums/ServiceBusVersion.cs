using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Infra.RequestResponseIntercept.Enums
{
    [DefaultValue(Ver01)]
    public enum ServiceBusVersion
    {
        Ver01 = 1,
        Ver02 = 2,
        Ver03 = 3,
        Ver04 = 4,
        Ver05 = 5,
        Ver06 = 6,
        Ver07 = 7,
        Ver08 = 8
    }
}
