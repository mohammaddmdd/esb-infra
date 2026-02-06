namespace Mediator.Dgt.Pod.Medad.CreateDocument.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public string File { get; set; }

    public static ResultData Create(Response data)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            File = data.ResponseData?.File,
            ReferenceNumber = data.ReferenceNumber
        };
    }
}
