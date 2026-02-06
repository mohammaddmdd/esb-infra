using Mediator.Dgt.Pod.Medad.DocumentPreview.Helpers;

namespace Mediator.Dgt.Pod.Medad.DocumentPreview.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// OutputModels :responseType => ApiOption ,slug => Slug
        /// </summary>

        public static Dictionary<string, string> Create(string responseType)
        {
            if (string.IsNullOrWhiteSpace(responseType))
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNull(queryString, "responseType", responseType);
           
            return queryString;
        }

    }
}
