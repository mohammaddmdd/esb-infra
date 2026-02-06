using Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResultModels
{
    public class Resultwallet
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public static Resultwallet Create(Responsewallet data)
        {
            if (data == null)
                return null;

            return new Resultwallet()
            {

                Name = data.Name,
                Code = data.Code

            };
        }

    }
}
