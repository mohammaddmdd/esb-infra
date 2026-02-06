using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper
{
    public class GenericMapper : IMapper
    {

        private readonly global::AutoMapper.IMapper _mapper;

        public GenericMapper(global::AutoMapper.IMapper mapper)
        {
            _mapper = mapper;
        }

        public TDestination Map<TDestination, TSource>(TSource source)
        {
            return _mapper.Map<TDestination>(source);
        }

        public List<TDestination> Map<TDestination, TSource>(List<TSource> source)
        {
            return source.Select(Map<TDestination, TSource>).ToList();
        }
    }
}
