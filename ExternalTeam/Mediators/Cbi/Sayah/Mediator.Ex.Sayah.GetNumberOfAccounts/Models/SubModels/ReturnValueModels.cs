
using SharedLibrary_Temp;

namespace Mediator.Ex.Sayah.GetNumberOfAccounts.Models.SubModels
{
    public class ReturnValueResult
    {
        public string EnferadiGheireTejari { get; set; }

        public string MoshtarakGheireTejari { get; set; }

        public string EnferadiGheireTejariRaked { get; set; }

        public string MoshtarakGheireTejariRaked { get; set; }

        public string EnferadiGheireTejariNotLabled { get; set; }

        public string MoshtarakGheireTejariNotLabled { get; set; }

        public static ReturnValueResult Create(ReturnValue returnValue)
        {
            if(returnValue is null)
                return null;
            return new ReturnValueResult
            {
                EnferadiGheireTejari = !string.IsNullOrWhiteSpace(returnValue.EnferadiGheireTejari) ? returnValue.EnferadiGheireTejari : string.Empty,
                MoshtarakGheireTejari = !string.IsNullOrWhiteSpace(returnValue.MoshtarakGheireTejari) ? returnValue.MoshtarakGheireTejari : string.Empty,
                MoshtarakGheireTejariNotLabled = !string.IsNullOrWhiteSpace(returnValue.MoshtarakGheireTejari_NotLabled) ? returnValue.MoshtarakGheireTejari_NotLabled : string.Empty,
                EnferadiGheireTejariRaked = !string.IsNullOrWhiteSpace(returnValue.EnferadiGheireTejari_Raked) ? returnValue.EnferadiGheireTejari_Raked : string.Empty,
                MoshtarakGheireTejariRaked = !string.IsNullOrWhiteSpace(returnValue.MoshtarakGheireTejari_Raked) ? returnValue.MoshtarakGheireTejari_Raked : string.Empty,
                EnferadiGheireTejariNotLabled = !string.IsNullOrWhiteSpace(returnValue.EnferadiGheireTejari_NotLabled) ? returnValue.EnferadiGheireTejari_NotLabled : string.Empty,

            };
        }
    }
}
