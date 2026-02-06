using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;

public class ResultBreadcrumb
{
    public string Hash { get; set; }

    public string Name { get; set; }

    public List<string> Attributes { get; set; }

    public static ResultBreadcrumb Create(ResponseBreadcrumb data)
    {
        if (data == null)
            return null;

        return new ResultBreadcrumb
        {
            Hash = data.Hash,
            Attributes = data.Attributes,
            Name = data.Name
        };
    }
}
