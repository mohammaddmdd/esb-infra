namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;

public class CommonHelper
{
    public static void AddOnNotNullOrEmpty(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
    {
        if (!string.IsNullOrWhiteSpace(data))
            dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
    }

}