using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultPolTransfer
    {
        public long? Id { get; set; }

        public string Status { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string ReferenceId { get; set; }

        public string SendingDate { get; set; }

        public string DoneDate { get; set; }

        public string TransactionId { get; set; }

        internal static ResultPolTransfer Create(ResponsePolTransfer data)
        {
            if (data == null)
                return null;

            return new ResultPolTransfer()
            {
                Id = data.Id,
                Status = data.Status,
                SrcToolCode = data.SrcToolCode,
                SrcToolId = data.SrcToolId,
                ReferenceId = data.ReferenceId,
                SendingDate = data.SendingDate,
                DoneDate = data.DoneDate,
                TransactionId = data.TransactionId,
            };
        }
    }
}
