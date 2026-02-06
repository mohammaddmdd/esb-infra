using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;
using Microsoft.Extensions.Logging;


namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;

public class ResultGetLastFile
{
    public ResultFolder Folder { get; set; }

    public List<ResultFolderInformation> FolderInformations { get; set; }

    public List<ResultBreadcrumb> Breadcrumb { get; set; }

    public long? Count { get; set; }

    public ResultLink Links { get; set; }

    public static ResultGetLastFile Create(ResponseGetLastFile data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultGetLastFile
        {
            Breadcrumb = data.Breadcrumb?.Select(ResultBreadcrumb.Create).ToList(),
            Count = data.Count,
            Links = ResultLink.Create(data.Links),
            Folder = ResultFolder.Create(data.Entity, logger),
            FolderInformations = data.List?.Select(x => ResultFolderInformation.Create(x, logger)).ToList(),
        };
    }
}
