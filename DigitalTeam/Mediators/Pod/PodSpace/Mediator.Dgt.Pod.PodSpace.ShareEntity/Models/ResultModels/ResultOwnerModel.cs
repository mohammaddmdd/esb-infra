using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResultModels;

public class ResultOwner : ResultBaseUser
{
    public string Name { get; set; }

    public List<string> Roles { get; set; }

    public static ResultOwner Create(ResponseOwner data)
    {
        if (data == null)
            return null;

        return new ResultOwner
        {
            Username = data.Username,
            SsoId = data.SsoId,
            Roles = data.Roles,
            Name = data.Name,
            Type = data.Type
        };
    }
}