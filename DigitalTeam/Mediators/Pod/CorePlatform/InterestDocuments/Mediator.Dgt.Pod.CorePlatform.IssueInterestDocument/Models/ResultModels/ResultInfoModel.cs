using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.ResultModels
{
    public class ResultInfo
    {

        public string UniqueId { get; set; }

        public string TransactionType { get; set; }

        public string CreationDate { get; set; }
        public bool? Canceled { get; set; }

        public List<ResultDocument> Documents { get; set; }

        public static ResultInfo Create(ResponseData data , ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultInfo()
            {
               CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger) ,
               TransactionType = data.TransactionType,
               UniqueId = data.UniqueId,
               Canceled = data.Canceled,
               Documents = data.DocumentSrv?.Select(x=>ResultDocument.Create(x,logger)).ToList()
            };
        }
    }
}
