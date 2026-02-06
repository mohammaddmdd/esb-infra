namespace Mediator.Ex.Sitaad.Safteh.RoleInquiry.Models.SubModels
{
    public class ResultData
    {
        
        public string Role { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null)
                return null;

            return new ResultData
            {
                Role = info.Role
            };
        }
    }
}