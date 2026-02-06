using Mediator.Dgt.Pod.PodSpace.CreateFolder.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder.Models.ResultModels;

public class ResultUser
{
    public string Username { get; set; }

    public string Name { get; set; }

    public long? SsoId { get; set; }

    public string Type { get; set; }

    public List<string> Roles { get; set; }


    public static ResultUser Create(ResponseUser data)
    {
        if (data is null)
            return null;

        return new ResultUser
        {
            Name = data.Name,
            Roles = data.Roles,
            SsoId = data.SsoId,
            Username = data.Username,
            Type = data.Type,
        };
    }

}
