using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Helpers;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models;

public class OutputRequest
{
    public static Dictionary<string, string> Create(InputRequest inputRequest)
    {

        if (inputRequest == null)
            return null;

        var dictionary = new Dictionary<string, string>();

        CommonHelper.AddOnNotNull(dictionary, "start", inputRequest.Start);
        CommonHelper.AddOnNotNull(dictionary, "size", inputRequest.Size);
        CommonHelper.AddOnNotNullOrEmpty(dictionary, "order", inputRequest.Order);
        CommonHelper.AddOnNotNull(dictionary, "isDesc", inputRequest.IsDesc);
        CommonHelper.AddOnNotNull(dictionary, "breadcrumb", inputRequest.Breadcrumb);
        CommonHelper.AddOnNotNullOrEmpty(dictionary, "shareHash", inputRequest.ShareHash);
        CommonHelper.AddOnNotNullOrEmpty(dictionary, "password", inputRequest.Password);
        CommonHelper.AddOnNotNull(dictionary, "filterAttribute", inputRequest.FilterAttribute);
        CommonHelper.AddOnNotNullOrEmpty(dictionary, "filterValue", inputRequest.FilterValue);
        CommonHelper.AddOnNotNullOrEmpty(dictionary, "sequentialOrder", inputRequest.SequentialOrder);


        return dictionary;

    }
}