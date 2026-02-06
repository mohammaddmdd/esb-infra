using Mediator.Dgt.Pod.Medad.UploadFile.Helpers;
using Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models.ResultModels;

public class ResultInResult
{
    public string Path { get; set; }

    public string Date { get; set; }

    public ResultUpload ResultUpload { get; set; }


    public static ResultInResult Create(ResponseFile data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultInResult
        {
            Date = data.Timestamp.ConvertToDateTime(logger).ToPersianDate(logger),
            Path = data.Path,
            ResultUpload = ResultUpload.Create(data.Result, logger)
        };
    }
}