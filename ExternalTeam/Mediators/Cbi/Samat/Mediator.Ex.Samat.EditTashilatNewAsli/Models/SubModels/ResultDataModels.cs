using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.EditTashilatNewAsli.Models.SubModels
{
    public class ResultData
    {
        public bool? ReturnValue { get; set; }

        public static ResultData Set(EditTashilatNewAsliResult response)
        {
            if (response is null) return null;

            return new ResultData
            {
                ReturnValue = response.ReturnValue.ToSafeBool()
            };
        }
    }
}
