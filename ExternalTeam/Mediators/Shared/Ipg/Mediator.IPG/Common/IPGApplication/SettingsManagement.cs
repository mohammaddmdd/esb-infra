using System;

namespace Fanap.IPG.Common.IPGApplication
{
   public static class SettingsManagement
    {     
        public static T GetSettings<T>() where T : IBaseSetting
        {
            var result = default(T);
            try
            {
              
            }
            catch (Exception ex)
            {
              
            }
            return result;
        }

        public static T GetSetting<T>(string propName)
        {
            var propVal = default(T);
            try
            {
                //var settings = GetSettingsFromPool();
                //var prop = settings.GetType().GetProperties().Single(a => a.Name == propName);
                //propVal = (T)prop.GetValue(settings, null);
            }
            catch (Exception ex)
            {
      
            }
            return propVal;
        }            
    }
}
