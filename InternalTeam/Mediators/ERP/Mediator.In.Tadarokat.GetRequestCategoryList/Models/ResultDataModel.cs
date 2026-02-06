using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.Tadarokat.GetRequestCategoryList.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public int? TotalCount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TotalCount = responseModel.Data?.TotalCount,
                Result = responseModel.Data?.DataItems?.Select(item => new ResultData
                {
                    Id = item.Id,
                    Name = item.Name,
                    IsSelectable = item.IsSelectable,
                    Description = item.Description,
                    Level = item.Level,
                    Children = item.Children,
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string IsSelectable { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string Description { get; set; }
        public string Level { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Child[] Children { get; set; }
    }
}