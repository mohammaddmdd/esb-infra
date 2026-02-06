using Mediator.Ex.Pod.PodPublicEntity.Models;

namespace Test.Unit.Mediators.Pod.Tilin.PodPublicEntity.Builders
{
    public class ResponseModelBuilder
    {
        #region PrivateFields

        private readonly int _successStatus = 200;
        private readonly string _path = "POST /api/files/I2OBQS4EZ5YMVUAJ/public";
        private readonly string _timestamp = "2021-10-13T06:51:24.307+00:00";
        private readonly string _reference = "a7a8c199-cec9-39b6-89c6-a0cbc73e2321-cloudysky";

        private readonly ResponseData _result;
        private readonly string _hash = "I4GQIIDO4535IUVPP4KX";
        private readonly string _entityType = "FILE";
        private readonly string _type = "PUBLIC";
        private readonly string _level = "VIEW";
        private readonly long _expiration = 1634342399000;
        private readonly long _created = 1633870557019;
        private readonly long _updated = 1633870557025;

        private readonly EntityResponse _entity;
        private readonly string _entityhash = "I2OBQS4EZ5YMVUAJ";
        private readonly string _entityName = "test";
        private readonly string _enType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        private readonly string _parentHash = "OC99YH9W91SUGPS3";

        private readonly PersonResponse _owner;
        private readonly string _ownerUsername = "DOTIN-ESB";
        private readonly string _ownerName = "مائده شکوهی مجد";
        private readonly long _ownerSsoId = 17505416;
        private readonly string _ownerAvatar = "https://core.pod.ir:443/nzh/image/?imageId=225668&width=900&height=675&hashCode=16c46c6c464-0.763628927705217";
        private readonly string[] _owneRoles = { "USER_ROLE" };

        private readonly PersonResponse _uploader;
        private readonly string _uploaderUsername = "DOTIN-ESB";
        private readonly string _uploaderName = "مائده شکوهی مجد";
        private readonly long _uploaderSsoId = 17505416;
        private readonly string _uploaderAvatar = "https://core.pod.ir:443/nzh/image/?imageId=225668&width=900&height=675&hashCode=16c46c6c464-0.763628927705217";
        private readonly string[] _uploaderRoles = { "USER_ROLE" };

        private readonly string[] _attributes = { };
        private readonly long _enCreated = 1633357644102;
        private readonly long _enUpdated = 1633870557024;
        private readonly string _extension = "docx";
        private readonly long _size = 11920;
        private readonly long _postId = 5280797;
        private readonly int _version = 0;
        private readonly string _thumbnail = "THUMBNAIL_EXIST_PNG";

        private readonly PersonResponse _creator;
        private readonly string _creatorUsername = "DOTIN-ESB";
        private readonly string _creatorName = "مائده شکوهی مجد";
        private readonly long _creatorSsoId = 17505416;
        private readonly string _creatorAvatar = "https://core.pod.ir:443/nzh/image/?imageId=225668&width=900&height=675&hashCode=16c46c6c464-0.763628927705217";
        private readonly string[] _creatorRoles = { "USER_ROLE" };

        //private readonly int _failedStatue = 400;
        //private readonly string _error = "Invalid date";
        //private readonly string _message = "تاریخ قبل از زمان فعلی تعریف شده است.";

        #endregion

        public Response BuildPodSuccessResponse()
        {
            return new Response()
            {
                Status = _successStatus,
                Timestamp = _timestamp,
                Path = _path,
                Reference = _reference,
                Result = new ResponseData
                {
                    Hash = _hash,
                    Entity = new EntityResponse
                    {
                        Hash = _entityhash,
                        Name = _entityName,
                        Type = _enType,
                        ParentHash = _parentHash,
                        Attributes = _attributes,
                        Created = _enCreated,
                        Updated = _enUpdated,
                        Extension = _extension,
                        Size = _size,
                        PostId = _postId,
                        Version = _version,
                        Thumbnail = _thumbnail,
                        Owner = new PersonResponse
                        {
                            Username = _ownerUsername,
                            Name = _ownerName,
                            SsoId = _ownerSsoId,
                            Avatar = _ownerAvatar,
                            Roles = _owneRoles
                        },
                        Uploader = new PersonResponse
                        {
                            Username = _uploaderUsername,
                            Name = _uploaderName,
                            SsoId = _uploaderSsoId,
                            Avatar = _uploaderAvatar,
                            Roles = _uploaderRoles
                        }
                    },
                    EntityType = _entityType,
                    Type = _type,
                    Level = _level,
                    Expiration = _expiration,
                    Created = _created,
                    Updated = _updated,
                    Creator = new PersonResponse
                    {
                        Username = _creatorUsername,
                        Name = _creatorName,
                        SsoId = _creatorSsoId,
                        Avatar = _creatorAvatar,
                        Roles = _creatorRoles
                    }
                },
            };
        }

        public Response BuildPodFailedResponseWithInvalidExpiratioe()
        {
            return new Response()
            {
                Status = 400,
                Error = "Invalid date",
                Message = "تاریخ قبل از زمان فعلی تعریف شده است.",
                Path = _path,
                Timestamp = _timestamp,
                Reference = _reference
            };
        }

        public Response BuildPodFailedResponseWithInvalidHash()
        {
            return new Response()
            {
                Status = 404,
                Error = "File or Folder not found",
                Message = "فایل یا پوشه ی مورد نظر پیدا نشد.",
                Path = "POST /api/files/I2OBQS4EZ5YMVUA/public",
                Timestamp = _timestamp,
                Reference = _reference
            };
        }

        public Response BuildPodFailedResponseWithInvalidAuthorization()
        {
            return new Response()
            {
                Status = 401,
                Error = "Unauthorized",
                Message = "Unauthorized",
                Path = _path,
                Timestamp = _timestamp,
                Reference = _reference
            };
        }
    }
}

