namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Helpers
{
    public static class ExtensionMethods
    {
        public static bool IsExceded(this long size, int maxSize) => size > maxSize;
    }
}
