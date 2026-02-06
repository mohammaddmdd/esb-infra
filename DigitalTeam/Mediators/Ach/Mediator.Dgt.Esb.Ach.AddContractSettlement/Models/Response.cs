using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Esb.Ach.AddContractSettlement.Models
{
    public enum ResponseRsCodes
    {
        UnknownError = 0,
        Success = 1,
        InvalidInput = 1038,
        EntityNotFound = 1122,
        EntityDuplicate = 1064,
        InternalServerError = 2949
    }

    public class Response
    {
        public long NewContractId { get; set; }
        public bool IsSuccess { get; set; } = false;
        public string FailureMessage { get; set; }
        public ResponseRsCodes RsCode { get; set; }
        public List<ErrorItem> Errors { get; set; } = new List<ErrorItem>();
    }

}