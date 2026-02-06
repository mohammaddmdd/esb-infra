
namespace Mediator.Ex.Pod.PodUploadFile.Models
{

    public class OwnerResponse : UserResponse
    {
    }

    public class OwnerResult : UserResult
    {
        public static OwnerResult Set(OwnerResponse ownerResponse)
        {
            if (ownerResponse == null)
                return null;

            return new OwnerResult
            {
                Username = ownerResponse.Username,
                Name = ownerResponse.Name,
                SsoId = ownerResponse.SsoId,
                Avatar = ownerResponse.Avatar,
                Roles = ownerResponse.Roles
            };
        }
    }   
}
