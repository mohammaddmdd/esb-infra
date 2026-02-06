
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class MessageResponse
    {
        public string En { get; set; }

        public string Fa { get; set; }
    }

    public class MessageResult
    {
        public string En { get; set; }

        public string Fa { get; set; }

        public static MessageResult Set(MessageResponse model)
        {
            if (model is null) return null;

            return new MessageResult { En = model.En, Fa = model.Fa };
        }
    }
}
