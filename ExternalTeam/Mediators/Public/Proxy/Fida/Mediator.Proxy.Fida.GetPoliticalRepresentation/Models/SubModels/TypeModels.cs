namespace Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class NixTypeResult
    {
        public long? Id { get; set; }

        public string Type { get; set; }
    }

    public class TypeResult
    {
        public long? Id { get; set; }

        public string Type { get; set; }

        public static TypeResult Create(NixTypeResult nixType)
        {
            if (nixType is null)
                return null;

            return new TypeResult
            {
                Id = nixType.Id,
                Type = nixType.Type
            };
        }
    }
}
