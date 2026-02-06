namespace Mediator.Ex.Hovita.Barat.RoleInquiry.Models.SubModels;

public class ResultData
{
    public string Role { get; set; }


    public static ResultData Create(Info info)
    {
        if (info is null)
            return null;

        return new ResultData
        {
            Role = info.Role
        };
    }
}
