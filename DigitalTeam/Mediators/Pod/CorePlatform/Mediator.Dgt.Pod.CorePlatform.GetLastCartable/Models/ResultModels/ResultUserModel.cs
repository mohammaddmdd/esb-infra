
using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResultModels;

public class ResultUser : ResultBaseUser
{
    public static ResultUser Create(ResponseUser data)
    {
        if (data == null)
            return null;

        return new ResultUser
        {
            Id = data.Id,
            Name = data.Name,
            SsoId = data.SsoId,
            SsoIssuerCode = data.SsoIssuerCode
        };
    }
}
