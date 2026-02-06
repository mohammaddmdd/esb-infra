using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models.SubModels;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models
{
    public class OutputRequestTest
    {
        public int ClientBatchID { get; set; }

        public List<OutputRequestPostCodeTest> PostCodes { get; set; }

        public string Signature { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest()
            {
                ClientBatchID = inputRequest.ClientBatchID,
                PostCodes = inputRequest.PostCodes == null || !inputRequest.PostCodes.Any() ? null : inputRequest.PostCodes.Select(OutputRequestPostCodeTest.Set).ToList(),
                Signature = string.Empty
            };
        }
    }
}
