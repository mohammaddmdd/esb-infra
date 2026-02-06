using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTM.Domain.TransferCards
{

    public interface ITransferCardQueryRepository
    {
        Task<List<TransferCardTransaction>> GetTransferCardToCardTransactionAsync(TransferCardDomainFilter filter);
    }
}
