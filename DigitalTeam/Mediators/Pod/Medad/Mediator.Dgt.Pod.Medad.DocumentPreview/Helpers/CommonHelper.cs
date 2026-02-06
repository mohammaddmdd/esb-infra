namespace Mediator.Dgt.Pod.Medad.DocumentPreview.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(propertyName, data);
        }
     
    }
}
