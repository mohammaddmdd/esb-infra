using Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models
{
    public class ResultData
    {
        //public string ErrorKind { get; set; } // Core,Pod

        //public ResultIssueDocument CoreResultData { get; set; }

        //public ResultPodTransfer PodResultData { get; set; }


        public ResultTransferTransaction TransferTransaction { get; set; }

        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(ResultPodTransfer podResultData)
        {
            return new ResultData()
            {
                //ErrorKind = errorKind.ToString(),
                //CoreResultData = coreResultData,
                //PodResultData = podResultData,
                Count = podResultData.ResultData.Count,
                Ott = podResultData.ResultData.Ott,
                ReferenceNumber = podResultData.ResultData.ReferenceNumber,
                TransferTransaction = podResultData.ResultData.TransferTransaction
            };
        }



    }
}
