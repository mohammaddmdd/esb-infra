using System.Linq;
using System.Text;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Pod.PodUploadFile.Helpers;

namespace Mediator.Ex.Pod.PodUploadFile.Models
{ 
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNull(queryString, "folderHash", inputRequest.FolderHash);
            CommonHelper.AddOnNotNull(queryString, "path", inputRequest.Path);
            CommonHelper.AddOnNotNull(queryString, "userMetadata", inputRequest.UserMetadata);
            CommonHelper.AddOnNotNull(queryString, "description", inputRequest.Description);
            CommonHelper.AddOnNotNull(queryString, "isPublic", inputRequest.IsPublic.ToSafeString());
            CommonHelper.AddOnNotNull(queryString, "postProcess", inputRequest.PostProcess);
            CommonHelper.AddOnNotNull(queryString, "unimportant", inputRequest.Unimportant);
            CommonHelper.AddOnNotNull(queryString, "uploadKey", inputRequest.UploadKey);
            CommonHelper.AddOnNotNull(queryString, "delegationHash", inputRequest.DelegationHash);

            if (inputRequest.Tags != null && inputRequest.Tags.Any())
                CommonHelper.AddOnNotNull(queryString, "tags", inputRequest.Tags);
            if (inputRequest.ZoneNames != null && inputRequest.ZoneNames.Any())
                CommonHelper.AddOnNotNull(queryString, "zoneNames", inputRequest.ZoneNames);
            
            return queryString;
        }
    }
}
