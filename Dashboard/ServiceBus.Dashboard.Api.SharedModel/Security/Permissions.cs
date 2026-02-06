namespace ServiceBus.Dashboard.Api.SharedModel.Security
{
    public class Permission : PermisionEnumeration
    {
        public static Permission Module = new(nameof(Module), "ماژول", AccessType.CRUD, AccessGroupType.Module);
        public static Permission ModuleAuthentication_NoAuth = new(nameof(ModuleAuthentication_NoAuth), "احراز هویت NoAuth", AccessType.Specific, AccessGroupType.Module);
        public static Permission ModuleEndPoint = new(nameof(ModuleEndPoint), "آدرس‌های ماژول", AccessType.CRUD, AccessGroupType.Module);
        public static Permission ModuleMessagingMapping = new(nameof(ModuleMessagingMapping), "نگاشت پیام ماژول", AccessType.CRUD, AccessGroupType.Module);
        public static Permission ModuleHeader = new(nameof(ModuleHeader), "هدر ماژول", AccessType.CRUD, AccessGroupType.Module);
        public static Permission ModuleStaticValue = new(nameof(ModuleStaticValue), "مقدار ثابت ماژول", AccessType.CRUD, AccessGroupType.Module);

        public static Permission ModuleApi = new(nameof(ModuleApi), "سرویس ماژول", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiBatchRequest = new(nameof(ModuleApiBatchRequest), "وضعیت درخواست گروهی سرویس ماژول", AccessType.RU, AccessGroupType.ModuleApi);
        public static Permission ModuleApiCaching = new(nameof(ModuleApiCaching), "وضعیت کش سرویس", AccessType.RU, AccessGroupType.ModuleApi);
        public static Permission ModuleApiCircuitBreaker = new(nameof(ModuleApiCircuitBreaker), "وضعیت سیرکت بریکر", AccessType.RU, AccessGroupType.ModuleApi);
        public static Permission ModuleApiRegex = new(nameof(ModuleApiRegex), "عبارات با قاعده سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiInputOutputType = new(nameof(ModuleApiInputOutputType), "نوع ورودی/خروجی سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiAppSetting = new(nameof(ModuleApiAppSetting), "تنظیمات سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiCacheItem = new(nameof(ModuleApiCacheItem), "آیتم کش سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiStaticValue = new(nameof(ModuleApiStaticValue), "مقدار ثابت سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiHeader = new(nameof(ModuleApiHeader), "هدر سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiClone = new(nameof(ModuleApiClone), "کلون سازی سرویس", AccessType.Specific, AccessGroupType.ModuleApi);
        public static Permission ModuleApiDownload = new(nameof(ModuleApiDownload), "دانلود سرویس", AccessType.Specific, AccessGroupType.ModuleApi);
        public static Permission ModuleApiUpload = new(nameof(ModuleApiUpload), "بارگذاری سرویس", AccessType.Specific, AccessGroupType.ModuleApi);
        public static Permission ModuleApiSoapReplace = new(nameof(ModuleApiSoapReplace), "پارامتر جایگزین soap", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiUpload_Swagger = new(nameof(ModuleApiUpload_Swagger), "بارگذاری سرویس از swagger", AccessType.Specific, AccessGroupType.ModuleApi);
        public static Permission ModuleApiOperation = new(nameof(ModuleApiOperation), "عملیات پردازشی سرویس", AccessType.Specific, AccessGroupType.ModuleApi);
        public static Permission ModuleApiPostman = new(nameof(ModuleApiPostman), "Postman سرویس", AccessType.CRUD, AccessGroupType.ModuleApi);
        public static Permission ModuleApiPostmanDownload = new(nameof(ModuleApiPostmanDownload), "دانلود Postman", AccessType.Specific, AccessGroupType.ModuleApi);

        public static Permission ModuleApiBusinessRule = new(nameof(ModuleApiBusinessRule), "قوانین کسب و کار سرویس", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiBusinessRule_Internal = new(nameof(ModuleApiBusinessRule_Internal), "قوانین کسب و کار سرویس-داخلی", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiBusinessRule_ServiceOriented = new(nameof(ModuleApiBusinessRule_ServiceOriented), "قوانین کسب و کار سرویس-سرویس محور", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiBusinessRule_Output = new(nameof(ModuleApiBusinessRule_Output), "قوانین کسب و کار سرویس-خروجی", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiBusinessRule_OutputFilter = new(nameof(ModuleApiBusinessRule_OutputFilter), "قوانین کسب و کار سرویس-فیلتر خروجی", AccessType.CRUD, AccessGroupType.BusinessRule);

        public static Permission BusinessRuleCP = new(nameof(BusinessRuleCP), "کپی و بارگذاری قوانین کسب و کار", AccessType.Specific, AccessGroupType.BusinessRule);
        public static Permission BusinessRuleIE = new(nameof(BusinessRuleIE), "دانلود/آپلود قوانین کسب و کار", AccessType.Specific, AccessGroupType.BusinessRule);

        public static Permission ModuleApiSubscriptionBusinessRule = new(nameof(ModuleApiSubscriptionBusinessRule), "قوانین کسب و کار دسترسی", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiSubscriptionBusinessRule_Internal = new(nameof(ModuleApiSubscriptionBusinessRule_Internal), "قوانین کسب و کار دسترسی-داخلی", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiSubscriptionBusinessRule_ServiceOriented = new(nameof(ModuleApiSubscriptionBusinessRule_ServiceOriented), "قوانین کسب و کار دسترسی-سرویس محور", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiSubscriptionBusinessRule_Output = new(nameof(ModuleApiSubscriptionBusinessRule_Output), "قوانین کسب و کار دسترسی-خروجی", AccessType.CRUD, AccessGroupType.BusinessRule);
        public static Permission ModuleApiSubscriptionBusinessRule_OutputFilter = new(nameof(ModuleApiSubscriptionBusinessRule_OutputFilter), "قوانین کسب و کار دسترسی-فیلتر خروجی", AccessType.CRUD, AccessGroupType.BusinessRule);

        public static Permission ModuleApiStep = new(nameof(ModuleApiStep), "گام سرویس ماژول", AccessType.CRUD, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiProp = new(nameof(ModuleApiProp), "متغیرهای سرویس", AccessType.CRUD, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiStepPropMapping = new(nameof(ModuleApiStepPropMapping), "نگاشت متغیر سرویس", AccessType.CRUD, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiStepDataMapping = new(nameof(ModuleApiStepDataMapping), "نگاشت داده سرویس", AccessType.CRUD, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiStepDecision = new(nameof(ModuleApiStepDecision), "تصمیمات سرویس", AccessType.CRUD, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiStepHeader = new(nameof(ModuleApiStepHeader), "هدر گام سرویس", AccessType.CRUD, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiStepOperation = new(nameof(ModuleApiStepOperation), "عملیات پردازشی گام", AccessType.Specific, AccessGroupType.ModuleApiStep);
        public static Permission ModuleApiStepClient = new(nameof(ModuleApiStepClient), "لیست دسترسی کلاینت‌‌", AccessType.CRUD, AccessGroupType.ModuleApiStep);

        public static Permission ClientStaticValue = new(nameof(ClientStaticValue), "مقدار ثابت کلاینت", AccessType.CRUD, AccessGroupType.Access);
        public static Permission SubscriptionStaticValue = new(nameof(SubscriptionStaticValue), "مقدار ثابت دسترسی", AccessType.CRUD, AccessGroupType.Access);


        public static Permission User = new(nameof(User), "کاربر", AccessType.CRUD, AccessGroupType.Dashboard);
        public static Permission User_Role = new(nameof(User_Role), "مدیریت نقش", AccessType.RU, AccessGroupType.Dashboard);
        public static Permission User_Access = new(nameof(User_Access), "مدیریت دسترسی", AccessType.RU, AccessGroupType.Dashboard);


        public static Permission Mediator = new(nameof(Mediator), "مدیاتور", AccessType.CRUD, AccessGroupType.Mediator);
        public static Permission MediatorConfigDownload = new(nameof(MediatorConfigDownload), "دانلود تنظیمات مدیاتورها", AccessType.Specific, AccessGroupType.Mediator);
        public static Permission MediatorConfigUpload = new(nameof(MediatorConfigUpload), "آپلود تنظیمات مدیاتورها", AccessType.Specific, AccessGroupType.Mediator);
        public static Permission MediatorFileUpload = new(nameof(MediatorFileUpload), "بروزرسانی فایل مدیاتور", AccessType.Specific, AccessGroupType.Mediator);
        public static Permission MediatorApi = new(nameof(MediatorApi), "سرویس های مرتبط", AccessType.CRUD, AccessGroupType.Mediator);
        public static Permission MediatorRegex = new(nameof(MediatorRegex), "عبارات با قاعده مدیاتور", AccessType.CRUD, AccessGroupType.Mediator);

        public static Permission BaseInfo_Zone = new(nameof(BaseInfo_Zone), "زون", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_Event = new(nameof(BaseInfo_Event), "رویداد ها", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_EventDetail = new(nameof(BaseInfo_EventDetail), " جزئیات رویداد", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AppSetting = new(nameof(BaseInfo_AppSetting), "تنظیمات", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AppSetting_Op = new(nameof(BaseInfo_AppSetting_Op), "تنظیمات - عملیاتی", AccessType.Specific, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AppSetting_Bu = new(nameof(BaseInfo_AppSetting_Bu), "تنظیمات - بیزنسی", AccessType.Specific, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AppSettingDownload = new(nameof(BaseInfo_AppSettingDownload), "دانلود تنظیمات", AccessType.Specific, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AppSettingUpload = new(nameof(BaseInfo_AppSettingUpload), "آپلود تنظیمات", AccessType.Specific, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AppSettingModuleApi = new(nameof(BaseInfo_AppSettingModuleApi), "سرویسهای تنظیمات", AccessType.Specific, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_Node = new(nameof(BaseInfo_Node), "نود", AccessType.CRUD, AccessGroupType.BaseInfo);

        public static Permission BaseInfo_InfraAppSetting = new(nameof(BaseInfo_InfraAppSetting), "تنظیمات زیرساخت", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_InfraAppSettingValue = new(nameof(BaseInfo_InfraAppSettingValue), " جزئیات تنظیمات زیرساخت", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_InfraAppSetting_Download = new(nameof(BaseInfo_InfraAppSetting_Download), "دانلود تنظیمات زیرساخت", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_InfraAppSetting_Upload = new(nameof(BaseInfo_InfraAppSetting_Upload), "آپلود تنظیمات زیرساخت", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_InfraAppSetting_Update = new(nameof(BaseInfo_InfraAppSetting_Update), "بروزرسانی تنظیمات زیرساخت", AccessType.CRUD, AccessGroupType.BaseInfo);

        public static Permission BaseInfo_BankVersion = new(nameof(BaseInfo_BankVersion), "نسخه فصلی بانکها", AccessType.CRUD, AccessGroupType.BaseInfo);

        public static Permission BaseInfo_ClientInfoServiceMapping = new(nameof(BaseInfo_ClientInfoServiceMapping), "نگاشت سرویس کلاینت اینفو", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_RegexRoll = new(nameof(BaseInfo_RegexRoll), "عبارت با قاعده", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_Endpoint = new(nameof(BaseInfo_Endpoint), "سرویس دهندگان", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_AMQueue = new(nameof(BaseInfo_AMQueue), "صف ها", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_MsgMapping = new(nameof(BaseInfo_MsgMapping), "نگاشت پیام های سیستم", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BankBin = new(nameof(BaseInfo_BankBin), "پیشوند بانکی (BIN)", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_Scope = new(nameof(BaseInfo_Scope), "اسکوپ", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_ScopeService = new(nameof(BaseInfo_ScopeService), "سرویس های اسکوپ", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRulesPropertyType = new(nameof(BaseInfo_BusinessRulesPropertyType), "نوع داده قوانین", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRulesPropertyOperator = new(nameof(BaseInfo_BusinessRulesPropertyOperator), "عملگر نوع داده قوانین", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_ResultMessage = new(nameof(BaseInfo_ResultMessage), "لیست پیام ها", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRuleTemplates = new(nameof(BaseInfo_BusinessRuleTemplates), "قالب قوانین", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRuleTemplate_Mediatorycle = new(nameof(BaseInfo_BusinessRuleTemplate_Mediatorycle), "قالب قوانین _ چرخه مدیاتور ", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRuleTemplates_ApiSubscription = new(nameof(BaseInfo_BusinessRuleTemplates_ApiSubscription), "قالب قوانین - سرویس ها و دسترسیها", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRuleTemplates_RuleType = new(nameof(BaseInfo_BusinessRuleTemplates_RuleType), "قالب قوانین - تعریف نوع های داده ای", AccessType.CRUD, AccessGroupType.BaseInfo);
        public static Permission BaseInfo_BusinessRuleTemplates_OverView = new(nameof(BaseInfo_BusinessRuleTemplates_OverView), "قالب قوانین - مشخصات", AccessType.CRUD, AccessGroupType.BaseInfo);

        public static Permission Clients_Customer = new(nameof(Clients_Customer), "لیست مشتریان", AccessType.CRUD, AccessGroupType.Clients);
        public static Permission Clients_Client = new(nameof(Clients_Client), "لیست کلاینت‌‌ها", AccessType.CRUD, AccessGroupType.Clients);
        public static Permission Clients_ValidAccount = new(nameof(Clients_ValidAccount), "لیست حسابهای کلاینت‌‌", AccessType.CRUD, AccessGroupType.Clients);
        public static Permission Clients_ClientIp = new(nameof(Clients_ClientIp), "لیست آی پی های کلاینت‌‌", AccessType.CRUD, AccessGroupType.Clients);
        public static Permission Clients_ClientBusinessRuleAccess = new(nameof(Clients_ClientBusinessRuleAccess), "لیست کلاینتهای تابعه‌‌", AccessType.CRUD, AccessGroupType.Clients);
        
        public static Permission History_List = new(nameof(History_List), "لیست تاریخچه تغییرات‌‌", AccessType.RU, AccessGroupType.History);

        public static Permission Subscriptions_SubscriptionsList = new(nameof(Subscriptions_SubscriptionsList), "لیست دسترسی", AccessType.CRUD, AccessGroupType.Subscriptions);
        public static Permission Subscriptions_SubscriptionApisList = new(nameof(Subscriptions_SubscriptionApisList), "سرویس های ماژول", AccessType.CRUD, AccessGroupType.Subscriptions);
        public static Permission Subscriptions_SubscriptionEndPointList = new(nameof(Subscriptions_SubscriptionEndPointList), "لیست محدودیت آدرس های ماژول", AccessType.CRUD, AccessGroupType.Subscriptions);
        public static Permission Subscriptions_SubscriptionIpLimitationList = new(nameof(Subscriptions_SubscriptionIpLimitationList), "لیست محدودیت‌های آی پی", AccessType.CRUD, AccessGroupType.Subscriptions);
        public static Permission Subscriptions_SubscriptionApiRuleList = new(nameof(Subscriptions_SubscriptionApiRuleList), "محدودیت های سرویس", AccessType.CRUD, AccessGroupType.Subscriptions);
        public static Permission Subscriptions_SubscriptionGroupRuleList = new(nameof(Subscriptions_SubscriptionGroupRuleList), "ثبت گروهی محدودیت دسترسی سرویس", AccessType.CRUD, AccessGroupType.Subscriptions);

        public static Permission CircuitBreaker_CurrentCircuitBreakerState = new(nameof(CircuitBreaker_CurrentCircuitBreakerState), "وضعیت", AccessType.CRUD, AccessGroupType.CircuitBreaker);
        public static Permission CircuitBreaker_CircuitBreakerStateChangeHistory = new(nameof(CircuitBreaker_CircuitBreakerStateChangeHistory), "تاریخچه", AccessType.CRUD, AccessGroupType.CircuitBreaker);

        public static Permission Deployment_Throttle = new(nameof(Deployment_Throttle), "پشتیبان محدودیت سرویس", AccessType.CRUD, AccessGroupType.Deployment);

        public static Permission Access_ClientInfoAccess = new(nameof(Access_ClientInfoAccess), "دسترسی های کلاینت اینفو", AccessType.CRUD, AccessGroupType.Access);
        public static Permission Access_ClientInfoAccessDetails = new(nameof(Access_ClientInfoAccessDetails), "جزییات دسترسی های کلاینت اینفو", AccessType.CRUD, AccessGroupType.Access);

        #region Contradictions

        public static Permission Contradiction_UnknownPaya = new(nameof(Contradiction_UnknownPaya), "مغایرت پایا (نامشخص)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_SuccessfulPaya = new(nameof(Contradiction_SuccessfulPaya), "مغایرت پایا (موفق)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_UnknownCard = new(nameof(Contradiction_UnknownCard), "مغایرت کارت (نامشخص)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_SuccessfulCard = new(nameof(Contradiction_SuccessfulCard), "مغایرت کارت (موفق)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_UnknownSatna = new(nameof(Contradiction_UnknownSatna), "مغایرت ساتنا (نامشخص)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_SuccessfulSatna = new(nameof(Contradiction_SuccessfulSatna), "مغایرت ساتنا (موفق)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_UnknownIssueDocument = new(nameof(Contradiction_UnknownIssueDocument), "مغایرت ثبت سند (نامشخص)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_UnknownSiagh = new(nameof(Contradiction_UnknownSiagh), "مغایرت سیاق (نامشخص)", AccessType.RU, AccessGroupType.Contradiction);
        public static Permission Contradiction_UnsuccessfulTransactionsInQueue = new(nameof(Contradiction_UnsuccessfulTransactionsInQueue), "تراکنش های ناموفق در صف", AccessType.RU, AccessGroupType.Contradiction);

        #endregion
        public static Permission Deployment_Cache = new(nameof(Deployment_Cache), "مدیریت کش", AccessType.CRUD, AccessGroupType.Deployment);
        public static Permission Deployment_ObjectStorageList = new(nameof(Deployment_ObjectStorageList), "مدیریت ذخیره ساز فایل", AccessType.CRUD, AccessGroupType.Deployment);
        public static Permission Deployment_VersionManagement = new(nameof(Deployment_VersionManagement), "مدیریت نسخه", AccessType.CRUD, AccessGroupType.Deployment);
        public static Permission Deployment_NodeAnalytics = new(nameof(Deployment_NodeAnalytics), "مشاهده وضعیت نودها", AccessType.Specific, AccessGroupType.Deployment);

        public Permission(string key, string value, AccessType accessType, AccessGroupType accessGroupType) : base(key, value, accessType, accessGroupType) { }

    }

}