using System.Collections.Generic;

namespace Mediator.In.ModernBanking.OfflineTransferDownloadDocuments.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, string>
            {
                { "Id", inputRequestModel.Id },
                { "FileHash", inputRequestModel.FileHash }
            };
        }
    }
}