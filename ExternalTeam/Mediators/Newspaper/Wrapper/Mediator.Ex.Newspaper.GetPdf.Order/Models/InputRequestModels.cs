using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Newspaper.GetPdf.Order.Models;

public class InputRequest
{
    public static void Validate(string input, string paramName)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038, new List<ErrorItem> { new ErrorItem{
                Code=1038,
                Desc="اطلاعات ورودي اشتباه مي باشد.",
                ParamName=paramName,
                ParamPath=paramName,
                }});

        }
    }

}
