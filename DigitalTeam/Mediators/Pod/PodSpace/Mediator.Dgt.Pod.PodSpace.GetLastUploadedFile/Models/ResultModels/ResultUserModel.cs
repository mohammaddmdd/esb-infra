using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;

public class ResultUser
{
    public string Username { get; set; }

    public string Name { get; set; }

    public long? SsoId { get; set; }

    public string Avatar { get; set; }

    public List<string> Roles { get; set; }


    public static ResultUser Create(ResponseUser data) 
    {
       if(data is null)
            return null;

        return new ResultUser
        {
            Name = data.Name,
            Roles = data.Roles,
            SsoId = data.SsoId,
            Username = data.Username,
            Avatar= data.Avatar,
        };
    }

}
