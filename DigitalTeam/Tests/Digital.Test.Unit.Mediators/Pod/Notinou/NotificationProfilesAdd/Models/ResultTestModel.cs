using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public string ReferenceId { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
