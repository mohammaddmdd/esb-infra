using Mediator.In.Core.AddPromissoryNoteAssurance.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AddPromissoryNoteAssurance.Helpers
{
    public class Validator
    {
        public static void ValidateInputRequest(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();

            if (!inputRequestModel.PromissoryNoteNumber.Any() || inputRequestModel.PromissoryNoteNumber.Any(item => string.IsNullOrWhiteSpace(item)))
            {
                errorItems.Add(new ErrorItem { Code = 2941, ParamName = "PromissoryNoteNumber" });
            }

            if (!inputRequestModel.PromissoryNoteAmount.Any() || inputRequestModel.PromissoryNoteAmount.Any(item => string.IsNullOrWhiteSpace(item)))
            {
                errorItems.Add(new ErrorItem { Code = 2941, ParamName = "PromissoryNoteAmount" });
            }

            if (errorItems.Any())
            {
                throw new MediatorException(string.Empty, 1038, errorItems);
            }
        }
    }
}
