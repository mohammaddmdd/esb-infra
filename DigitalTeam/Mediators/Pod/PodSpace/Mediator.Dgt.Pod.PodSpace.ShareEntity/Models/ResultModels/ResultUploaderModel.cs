using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResultModels;

public class ResultUploader : ResultBaseUser
{
    public string Name { get; set; }

    public List<string> Roles { get; set; }

    public static ResultUploader Create(ResponseUploader data)
    {
        if (data == null)
            return null;

        return new ResultUploader
        {
            Username = data.Username,
            SsoId = data.SsoId,
            Roles = data.Roles,
            Name = data.Name,
            Type = data.Type
        };
    }
}