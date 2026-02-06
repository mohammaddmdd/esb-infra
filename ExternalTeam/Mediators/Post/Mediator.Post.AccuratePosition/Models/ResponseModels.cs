using System.Collections.Generic;
using Mediator.Post.AccuratePosition.Models.SubModels;

namespace Mediator.Post.AccuratePosition.Models
{
    public class Response
    {
        public int? ResCode { get; set; }

        public string ResMsg { get; set; }

        public List<Data> Data { get; set; }        
    }
}
