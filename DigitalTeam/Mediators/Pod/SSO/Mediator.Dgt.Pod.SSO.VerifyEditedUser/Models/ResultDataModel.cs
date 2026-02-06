

namespace Mediator.Dgt.Pod.SSO.VerifyEditedUser.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public static ResultData Create(string referenceNumber)
    {
        return new ResultData
        {
            ReferenceNumber = referenceNumber
        };
    }
}
