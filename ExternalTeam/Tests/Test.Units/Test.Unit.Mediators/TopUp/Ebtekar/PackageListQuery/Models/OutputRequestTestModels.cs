using System.Collections.Generic;

namespace Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models
{
    public class OutputRequestTest
    {
        public string Operator { get; set; }

        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new Dictionary<string, string>
            {
                {nameof(Operator),inputRequest.Operator }
            };
        }
    }
}
