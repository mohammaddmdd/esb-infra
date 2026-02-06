

namespace Mediator.Ex.Newspaper.GetNews.Calculate.Models.SubModels
{
    public class Body
    {
        public string RequestId { get; set; }
        public string NationalId { get; set; }
        public string Code { get; set; }

        public static Body Create(string nationalId, string code, string requestId)
        {
            return new Body { RequestId = requestId, Code = code, NationalId = nationalId };
        }
    }
}
