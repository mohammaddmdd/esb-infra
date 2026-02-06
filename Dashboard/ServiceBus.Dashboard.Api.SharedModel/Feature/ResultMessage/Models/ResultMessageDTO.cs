using System.Collections.Generic;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Models
{
    public class ResultMessageDTO
    {
        public int RsCode { get; set; }
        public string Title { get; set; }
        public string FaMessage { get; set; }
        public string EnMessage { get; set; }
    }
}
