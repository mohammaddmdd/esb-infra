using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Fanap.IPG.Common
{
  public class LanguageManager : BaseLanguageManager
    {
        #region Fileds
        private const string CurrentBankCode = "57";//Default Pasargad
        private const string CurrentBankKeyPrefix = "Pasargad";//Default Pasargad

        private readonly ResourceManager _currentResourceManager;

        private readonly ResourceManager _banksResourceManager;

        private readonly ResourceManager _branchResourceManager;

        private readonly ResourceManager _organizationsResourceManager;

        private static LanguageManager _instance;

        private static object _instanceLockObj = new object();

        #endregion

        #region Properties

        public override string SelectedLanguage
        {
            get { return Fa; }
        }

        public override ResourceManager CurrentResourceManager
        {
            get { return _currentResourceManager; }
        }

        public static LanguageManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_instanceLockObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new LanguageManager();
                        }
                    }
                }
                return _instance;
            }
        }

        #endregion

        private LanguageManager()
        {
            var assembly = Assembly.Load("App_GlobalResources");
            _branchResourceManager = new ResourceManager("Resources.Branch", assembly);
        }

        public override void SetLanguage(CultureDetails cultureDetails)
        {
            string lang = GetCultureName(cultureDetails);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang);
        }
        
        public string GetBranchName(string branchCode)
        {
            string resourceKey = string.Format("{0}_BranchName_{1}", CurrentBankKeyPrefix, branchCode);
            CultureInfo cultureInfo = GetSelectedCultureInfo();
            string result = _branchResourceManager.GetString(resourceKey, cultureInfo);
            return result ?? string.Empty;
        }

    

    }
      public class CultureDetails 
    {
        public string CultureName { get; set; }
    }

    public abstract class BaseLanguageManager
    {
        #region const Properties

        public const string Fa = "fa-ir";
        public const string En = "en-us";

        public static List<string> CultureNames
        {
            get { return new List<string>() { Fa, En }; }
        }

        public bool IsFaLanguage
        {
            get { return string.Equals(SelectedLanguage, Fa, StringComparison.InvariantCultureIgnoreCase) ; }
        }

        #endregion

        #region Fields

        private readonly CultureDetails _fa_ir_CultureDetail;

        private readonly CultureDetails _en_us_CultureDetail;

        private readonly CultureInfo _fa_ir_CultureInfo;

        private readonly CultureInfo _en_us_CultureInfo;

        private readonly PersianCalendar _persianCalendar;

        private readonly Dictionary<string, string> _isoCodeToSwiftCode;

        #endregion

        #region abstract Properties

        public abstract string SelectedLanguage { get; }

        public abstract ResourceManager CurrentResourceManager { get; }

        #endregion

        protected BaseLanguageManager()
        {
            _persianCalendar = new PersianCalendar();
            _fa_ir_CultureInfo = new CultureInfo(Fa);
            _en_us_CultureInfo = new CultureInfo(En);
            _fa_ir_CultureDetail = new CultureDetails() { CultureName = Fa };
            _en_us_CultureDetail = new CultureDetails() { CultureName = En };
        }

        public CultureDetails SelectedCultureDetail
        {
            get
            {
                switch (SelectedLanguage.ToLower())
                {
                    case En:
                        return _en_us_CultureDetail;
                    case Fa:
                    default:
                        return _fa_ir_CultureDetail;
                }
            }
        }

        #region abstract methods

        public abstract void SetLanguage(CultureDetails cultureDetail);

        #endregion

        protected string GetCultureName(CultureDetails cultureDetails)
        {
            string lang = cultureDetails != null ? cultureDetails.CultureName : Fa;
            return lang;
        }

        #region Get String from Resources Methods

        public string GetString(string resourceKey)
        {
            CultureInfo cultureInfo = GetSelectedCultureInfo();
            return CurrentResourceManager.GetString(resourceKey, cultureInfo);
        }
        
        protected CultureInfo GetSelectedCultureInfo()
        {
            string tolowerLanguage = SelectedLanguage.ToLower();
            switch (tolowerLanguage)
            {
                case En:
                    return _en_us_CultureInfo;
                case Fa:
                default:
                    return _fa_ir_CultureInfo;
            }
        }

        #endregion

       
    }
}
