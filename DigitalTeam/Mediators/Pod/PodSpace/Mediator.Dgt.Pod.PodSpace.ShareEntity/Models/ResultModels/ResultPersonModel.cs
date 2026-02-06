using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResultModels;

public class ResultPerson : ResultBaseUser
{
    public string Avatar { get; set; }

    public static ResultPerson Create(ResponsePerson data)
    {
        if (data == null)
            return null;

        return new ResultPerson
        {
            Username = data.Username,
            Avatar = data.Avatar,
            SsoId = data.SsoId,
            Type = data.Type
        };
    }
}