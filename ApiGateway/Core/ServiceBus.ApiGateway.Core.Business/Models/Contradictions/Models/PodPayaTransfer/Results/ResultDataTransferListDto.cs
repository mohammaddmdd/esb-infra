using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Results
{
    public class ResultDataTransferListDto
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public List<ResultTransferListTransactionDto> TransferTransaction { get; set; }
    }
}