using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.EditTashilatNewTakmili.Models.SubModels
{
    public class ResultData
    {
        public bool? ReturnValue { get; set; }

        public static ResultData Set(EditTashilatNewTakmiliResult response)
        {
            if (response is null) return null;

            return new ResultData
            {
                ReturnValue = response.ReturnValue.ToSafeBool()
            };
        }
    }
}
