using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared
{
    public interface IMapper
    {
        List<TDestination> Map<TDestination, TSource>(List<TSource> source);

        TDestination Map<TDestination, TSource>(TSource sourec);
    }
}
