using Mediator.In.CCA.ScoringApiServices.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.CCA.ScoringApiServices.Common
{
    public static class Helper
    {
        public static void ValidateParameter( InputRequestModel inputRequestModel)
        {
            var erros = new List<ErrorItem>();
            
            if (inputRequestModel.SearchParameters.Any())
            {
                for (int i = 0; i < inputRequestModel.SearchParameters.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequestModel.SearchParameters[i].Name))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Name", ParamPath = $"SearchParameters[{i}].Name" });
                    }
                    if (string.IsNullOrEmpty(inputRequestModel.SearchParameters[i].Value))
                    {
                        erros.Add(new ErrorItem() { Code = 3064, ParamName = "Value", ParamPath = $"SearchParameters[{i}].Value" });
                    }
                }
            }
            else
                erros.Add(new ErrorItem() { Code = 1038, ParamPath = "SearchParameters", ParamName = "SearchParameters" });

            if (erros.Any())
                throw new MediatorException("ValidationErr", 1038, erros);

        }
    }
}
