using Mediator.Ex.Cms.Sahand.Idv.Models;
using Mediator.Ex.Cms.Sahand.Idv.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.Idv.Helpers
{
    public class PropertyMapHelper
    {
        public static Dictionary<string, KeyValuePair<string, object>?> Map(InputRequest inputRequest, CardInfoInputRequest cardInfo)
        {
            if (inputRequest == null || cardInfo == null)
                return null;

            return new Dictionary<string, KeyValuePair<string, object>?>
            {
                { "CardPAN", new KeyValuePair<string, object>("pan",cardInfo.Pan) },
                { "Card", new KeyValuePair<string, object>("pan",cardInfo.Pan) },
                { "Date", new KeyValuePair<string, object>("expireDate",cardInfo.ExpireDate) },
                { "Identifier", new KeyValuePair<string, object>("tokenRequestorId",inputRequest.TokenRequestorId) },
                { "TokenRequestorId", new KeyValuePair<string, object>("tokenRequestorId",inputRequest.TokenRequestorId) },
                { "uniqueReference", new KeyValuePair<string, object>("tokenUniqueReference",inputRequest.TokenUniqueReference) },
                { "TokenUniqueReference", new KeyValuePair<string, object>("tokenUniqueReference",inputRequest.TokenUniqueReference) },
                { "Nin", new KeyValuePair<string, object>("nationalCode",inputRequest.PersonInfo.NationalCode) },
            };
        }
    }
}
