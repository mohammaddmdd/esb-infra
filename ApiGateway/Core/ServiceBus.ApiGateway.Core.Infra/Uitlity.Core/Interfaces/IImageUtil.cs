
namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IImageUtil
    {
        string CompressToThumbnail(string base64String, int photoWidth, int photoHeight);
    }
}
