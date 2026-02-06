using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models.SubModels;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models
{
    public class InputRequestTest
    {
        public int ClientBatchID { get; set; }

        public List<InputRequestPostCodeTest> PostCodes { get; set; }

        public string Signature { get; set; }
    }
}
