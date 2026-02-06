
namespace Mediator.Ex.Newspaper.GetIdDescription.Calculate.Models
{
    public class OutputRequest
    {
        public string Id { get; set; }

        public static OutputRequest Create(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

           return new OutputRequest { Id = id };
        }
    }
}
