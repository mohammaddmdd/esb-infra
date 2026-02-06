using System;

namespace Mediator.Ex.Pod.PodPublicEntity.Helpers
{
    public static class CommonHelper
    {
        public static DateTime? GetLocalTimeFromUtcByMilliSec(this long inputMilliseconds)
        {
            return (new DateTime(1970, 1, 1)).AddMilliseconds(inputMilliseconds).ToLocalTime();
        }
    }
}
