
namespace Mediator.Ex.Pod.PodUploadFile.Models
{
    public class UploaderResponse : UserResponse
    {
        
    }

    public class UploaderResult : UserResult
    {
        public static UploaderResult Set(UploaderResponse uploaderResponse)
        {
            if (uploaderResponse == null)
                return null;

            return new UploaderResult
            {
                Username = uploaderResponse.Username,
                Name = uploaderResponse.Name,
                SsoId = uploaderResponse.SsoId,
                Avatar = uploaderResponse.Avatar,
                Roles = uploaderResponse.Roles
            };
        }
    }
}
