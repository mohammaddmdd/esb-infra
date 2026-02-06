//using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Helpers;
//using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;
//using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Shared;
//using Microsoft.Extensions.Logging;
//using System.Collections.Generic;
//using System.Linq;

//namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
//{
//    public class ResultProduct
//    {
//        public ResultCostSetting CostSetting { get; set; }

//        public string Description { get; set; }

//        public List<ResultEvent> Events { get; set; }

//        public long? Id { get; set; }

//        public string InsertTime { get; set; }

//        public string Name { get; set; }

//        public string UpdateTime { get; set; }

//        public static ResultProduct Create(ResponseProduct data, ILogger logger)
//        {
//            if (data == null)
//                return null;

//            return new ResultProduct()
//            {
//                CostSetting = ResultCostSetting.Create(data.CostSetting),
//                Description = data.Description,
//                Events = data.Events?.Select(ResultEvent.Create).ToList(),
//                Id = data.Id,
//                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
//                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
//                Name = data.Name
//            };
//        }
//    }
//}
