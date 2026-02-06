using Mediator.Ex.Pod.TransferList.Helpers;
using Mediator.Ex.Pod.TransferList.Interfaces;
using Mediator.Ex.Pod.TransferList.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.TransferList.Models
{
    public class InPure : IInputRequest
    {
        public int Offset { get; set; }

        public int Size { get; set; }

        public string SrcUserId { get; set; }

        public string Wallet { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string Type { get; set; }

        public string FromAmount { get; set; }

        public string ToAmount { get; set; }

        public string TransactionId { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        internal void Validate(int maxSize)
        {
            if (Size > maxSize)
                throw new MediatorException("InvalidOffsetOrSize", (int)ResultCodeTypes.WrongInputParameters, 
                    new List<ErrorItemWithValue>() { ExceptionHelper.GenerateError((int)ResultCodeTypes.MaxLimit, ConstVariable.RequestPropertySize) });
        }
    }
}
