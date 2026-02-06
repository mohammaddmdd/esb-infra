using Mediator.Dgt.Pod.Medad.GetAllDocuments.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// OutputModels :DocumentType => documentType  , Category => category  , AggregateCategory => aggregateCategory  , Size => limit  
        /// OutputModels : Offset => offset , Search => search  , SortBy => sortBy, SortOrder => sortOrder
        /// </summary>
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNull(queryString, "documentType", inputRequest.DocumentType);
            CommonHelper.AddOnNotNull(queryString, "category", inputRequest.Category);
            CommonHelper.AddOnNotNull(queryString, "aggregateCategory", inputRequest.AggregateCategory.ToSafeString());
            CommonHelper.AddOnNotNull(queryString, "limit", inputRequest.Size);
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNull(queryString, "search", inputRequest.Search);
            CommonHelper.AddOnNotNull(queryString, "sortBy", inputRequest.SortBy);
            CommonHelper.AddOnNotNull(queryString, "sortOrder", inputRequest.SortOrder);

            return queryString;
        }

    }
}
