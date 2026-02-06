using Mediator.In.Fraud.General.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Fraud.General.Helpers
{
    internal class Validator
    {
        internal static void ValidateInputRequest(IDispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string requestType)
        {
            List<ErrorItem> errors = [];

            if (!dispatcherMessage.RequestHeaders.TryGetValue("ApiKey", out var apiKey) || apiKey is null)
            {
                errors.Add(new ErrorItem { Code = 3064, ParamName = "ApiKey", ParamPath = "Header" });
            }

            BaseValidate(inputRequestModel, errors);

            switch (Enum.Parse(typeof(RequestType), requestType))
            {
                case RequestType.GetDocuments:
                case RequestType.RegisterConstraint:
                    break;

                case RequestType.GetConstraints:
                    TakeAndSkipValidate(inputRequestModel, errors);
                    break;

                case RequestType.GetConstraint:
                case RequestType.EnableConstraint:
                case RequestType.DisableConstraint:
                case RequestType.EditConstraint:
                    ConstraintIdValidate(inputRequestModel, errors);
                    break;

                default:
                    //errors.Add(new ErrorItem { Code = 3064, ParamName = nameof(inputRequestModel.RequestType) });
                    break;
            }

            if (errors.Count != 0)
            {
                throw new MediatorException("Invalid input request.", 1038, errors);
            }
        }

        private static void BaseValidate(InputRequestModel inputRequestModel, List<ErrorItem> errors)
        {

            if (string.IsNullOrWhiteSpace(inputRequestModel.FdmActor))
            {
                errors.Add(new ErrorItem { Code = 3064, ParamName = nameof(inputRequestModel.FdmActor) });
            }
            else if (!IsValidBase64(inputRequestModel.FdmActor))
            {
                errors.Add(new ErrorItem { Code = 1038, ParamName = nameof(inputRequestModel.FdmActor) });
            }
        }

        private static bool IsValidBase64(string input)
        {
            try
            {
                if (input.ToSafeBool())
                {
                    return false;
                }
                byte[] data = Convert.FromBase64String(input);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static void TakeAndSkipValidate(InputRequestModel inputRequestModel, List<ErrorItem> errors)
        {
            if (string.IsNullOrWhiteSpace(inputRequestModel.Take))
            {
                errors.Add(new ErrorItem { Code = 3064, ParamName = nameof(inputRequestModel.Take) });
            }
            else if (!StringHelper.IsDigit(inputRequestModel.Take))
            {
                errors.Add(new ErrorItem { Code = 1038, ParamName = nameof(inputRequestModel.Take) });
            }

            if (string.IsNullOrWhiteSpace(inputRequestModel.Skip))
            {
                errors.Add(new ErrorItem { Code = 3064, ParamName = nameof(inputRequestModel.Skip) });
            }
            else if (!StringHelper.IsDigit(inputRequestModel.Skip))
            {
                errors.Add(new ErrorItem { Code = 1038, ParamName = nameof(inputRequestModel.Skip) });
            }
        }

        private static void ConstraintIdValidate(InputRequestModel inputRequestModel, List<ErrorItem> errors)
        {
            if (string.IsNullOrWhiteSpace(inputRequestModel.ConstraintId))
            {
                errors.Add(new ErrorItem { Code = 3064, ParamName = nameof(inputRequestModel.ConstraintId) });
            }
            else if (!StringHelper.IsDigit(inputRequestModel.ConstraintId))
            {
                errors.Add(new ErrorItem { Code = 1038, ParamName = nameof(inputRequestModel.ConstraintId) });
            }
        }
    }
}
