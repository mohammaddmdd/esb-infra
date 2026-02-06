using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;


namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;

public class ResultLink
{
    public string NextPage { get; set; }

    public static ResultLink Create(ResponseLinks data) 
    {
        if(data is null)
            return null;

        return new ResultLink
        {
            NextPage = data.NextPage,
        };
    }
}
