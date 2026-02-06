using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners
{
    public interface IBtmGeneralReverseHandler
    {
        Task<BtmGeneralReverseResponse> Reverse(BtmGeneralReverseRequest btmGeneralReverseRequest);
    }

}