using Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models
{
    public class ResultData
    {
        public List<ResultTemplateInfo> TemplatesInfo { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                TemplatesInfo = response.Result?.List?.Select(ResultTemplateInfo.Create).ToList()
            };
        }
    }
}