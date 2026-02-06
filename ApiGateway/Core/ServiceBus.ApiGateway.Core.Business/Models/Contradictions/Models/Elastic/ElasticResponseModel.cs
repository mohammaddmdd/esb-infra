namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Elastic
{
    public class ElasticResponseModel
    {
        public Hits? hits { get; set; }
    }
    public class Hits
    {
        public List<Hit>? hits { get; set; }
    }

    public class Hit
    {
        public _Source? _source { get; set; }
    }

    public class _Source
    {
        public Inf? inf { get; set; }
    }

    public class Inf
    {
        public string RequestBody { get; set; }
    }

}
