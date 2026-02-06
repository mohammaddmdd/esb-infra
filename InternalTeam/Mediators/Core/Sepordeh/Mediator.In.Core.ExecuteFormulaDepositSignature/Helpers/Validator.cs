using Mediator.In.Core.ExecuteFormulaDepositSignature.Models.Requests;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ExecuteFormulaDepositSignature.Helpers
{
    internal class Validator
    {
        internal static void ValidateInputRequestHeader(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out string[] value))
            {
                throw new MediatorException("Invalid request header.", 1038, [new ErrorItem { Code = 3064, ParamName = "AccessToken", ParamPath = "Header" }]);
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = [value.FirstOrDefault().ToSafeString()];
            }
        }

        internal static void ValidateInputRequestBody(InputRequestModel inputRequestModel)
        {
            List<ErrorItem> errors = [];

            if (!inputRequestModel.DebtorSignatureInfoList.AnyNotNull())
            {
                errors.Add(new ErrorItem { Code = 3064, ParamName = "DebtorSignatureInfoList", ParamPath = "DebtorSignatureInfoList" });
            }

            for (int i = 0; i < inputRequestModel.DebtorSignatureInfoList.Count; i++)
            {
                var debtorSignatureInfo = inputRequestModel.DebtorSignatureInfoList[i];
                if (!debtorSignatureInfo.SelectedSignatures.AnyNotNull())
                {
                    errors.Add(new ErrorItem { Code = 3064, ParamName = "SelectedSignatures", ParamPath = $"DebtorSignatureInfoList[{i}]" });
                }
                else
                {
                    for (int j = 0; j < debtorSignatureInfo.SelectedSignatures.Count; j++)
                    {
                        var selectedSignature = debtorSignatureInfo.SelectedSignatures[j];
                        if (string.IsNullOrWhiteSpace(selectedSignature))
                        {
                            errors.Add(new ErrorItem { Code = 3064, ParamName = $"SelectedSignatures[{j}]", ParamPath = $"DebtorSignatureInfoList[{i}]" });
                        }
                    }
                }
            }

            if (errors.Count > 0)
            {
                throw new MediatorException("Invalid request body.", 1038, errors);
            }
        }
    }
}
