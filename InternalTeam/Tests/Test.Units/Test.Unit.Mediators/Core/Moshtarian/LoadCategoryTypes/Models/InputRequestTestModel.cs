using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Moshtarian.LoadCategoryTypes.Models
{
    public class InputRequestTestModel
    {
        public string CategoryName { get; set; }
    }
    public class ResultData
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class ResultDataModelJob
    {
        public string JobTitle { get; set; }
        public string JobCode { get; set; }
        public string JobStatus { get; set; }
        public string JobStatusName { get; set; }
        public string Id { get; set; }
    }
    }
