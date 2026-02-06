
using Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models.ResultModels;

public class ResultUser
{
    public string Username { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public List<string> Roles { get; set; }

    public long? SsoId { get; set; }


    public static ResultUser Create(ResponseBaseUser data)
    {
        if (data == null)
            return null;

        return new ResultUser
        {
            Name = data.Name,
            Roles = data.Roles,
            Type = data.Type,
            Username = data.Username,
            SsoId = data.SsoId
        };
    }
}
