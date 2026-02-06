using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.LoadCategoryTypes.Models
{
    public class ResultDataModel
    {
        public string Id { get; set; }
        public string Name { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StateId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IsoCode { get; set; }

        public static List<ResultDataModel> Create(List<CustomerBasicInfoVO> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
            {
                return null;
            }

            return
                responseModel.Select(x => new ResultDataModel
                {
                    Name = x.Name,
                    Id = x.Id,
                    Code = x.Code,
                    StateId = x.StateId,
                    IsoCode = x.IsoCode
                }).ToList();
        }
    }

    public class ResultDataModelJob
    {
        public string JobTitle { get; set; }
        public string JobCode { get; set; }
        public string JobStatus { get; set; }
        public string JobStatusName { get; set; }
        public string Id { get; set; }

        public static List<ResultDataModelJob> Create(List<JobTypeVO> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
            {
                return null;
            }

            return
                responseModel.Select(x => new ResultDataModelJob
                {
                    JobTitle = x.JobTitle,
                    JobCode = x.JobCode,
                    JobStatus = x.JobStatus,
                    JobStatusName = x.JobStatusName,
                    Id = x.Id,
                }).ToList();
        }
    }
}