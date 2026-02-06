using System.Collections.Generic;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models
{
    public class ResponseTest
    {
        public bool? Issuccess { get; set; }
        public int ResCode { get; set; }
        public string ResMsg { get; set; }
        public List<object> Data { get; set; }
    }
}
