namespace Mediator.Dgt.Pod.Medad.GetInputs.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public List<string> Inputs { get; set; }

    public static ResultData Create(Response data)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            Inputs = data.Data?.Inputs,
            ReferenceNumber = data.ReferenceNumber
        };
    }
}
