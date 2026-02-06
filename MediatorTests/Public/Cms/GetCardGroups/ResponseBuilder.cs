namespace MediatorTests.Public.Cms.GetCardGroups
{
    internal class ResponseBuilder
    {
        public string BuildCmsUnSuccessResponse()
        {
            return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                      <rsCode>BusinessException</rsCode>
                      <inputData>General</inputData>
                      <message>اطلاعات ورودي صحيح نیست</message>
                      <coreRSCode></coreRSCode>
                    </com.fanap.cms.service.valueobjects.ResponseVO>";
        }

        public string BuildUnSuccessExpectedEsbResponse()
        {
            return @"{
                      ""IsSuccess"": false,
                      ""RsCode"": 1651,
                      ""Message"": ""اطلاعات ورودي صحيح نیست""
                    }";
        }

        public string BuildCmsSuccessResponse()
        {
            return @"<com.fanap.cms.service.valueobjects.CardGroupListResponseVO>
                      <rsCode>Success</rsCode>
                      <inputData>General</inputData>
                      <message>عمليات با موفقيت انجام شد</message>
                      <coreRSCode></coreRSCode>
                      <cardGroupResponseVOs>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>گروه کارت نقدي شيرين</name>
                          <code>9</code>
                          <parentName>کارت هاي الکترونيکي</parentName>
                          <productTypeDesc>کارت نقدي شيرين</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>گروه کارت قسط - وحيديان</name>
                          <code>25</code>
                          <parentName>کارت هاي الکترونيکي</parentName>
                          <productTypeDesc>کارت قسط - وحيديان</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>گروه تست حذف entity</name>
                          <code>35</code>
                          <parentName>کارت هاي الکترونيکي</parentName>
                          <productTypeDesc>کارت نقدي(سوئيچ کارت دارد)</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>تست اعتبارسنجي</name>
                          <code>46</code>
                          <parentName>کارتهاي نقدي</parentName>
                          <productTypeDesc>کارت نقدي(سوئيچ کارت دارد)</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>اعتبار2</name>
                          <code>47</code>
                          <parentName>کارت هاي الکترونيکي</parentName>
                          <productTypeDesc>کارت هديه بدون مبلغ</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>6768</name>
                          <code>53</code>
                          <parentName>کارتهاي نقدي</parentName>
                          <productTypeDesc>کارت نقدي(سوئيچ کارت دارد)</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>card testi</name>
                          <code>70</code>
                          <parentName>کارتهاي نقدي</parentName>
                          <productTypeDesc>کارت نقدي(سوئيچ کارت دارد)</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>تستي رزا</name>
                          <code>72</code>
                          <parentName>کارتهاي نقدي</parentName>
                          <productTypeDesc>کارت نقدي(سوئيچ کارت دارد)</productTypeDesc>
                          <isActive>false</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>گروه کارت تست حذف entity از jsp شماره ۱</name>
                          <code>84</code>
                          <parentName>کارت هاي الکترونيکي</parentName>
                          <productTypeDesc>کارت نقدي(سوئيچ کارت دارد)</productTypeDesc>
                          <isActive>false</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                        <com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                          <name>گروه کارت تست حذف entity از jsp شماره 2</name>
                          <code>86</code>
                          <parentName>کارت هاي الکترونيکي</parentName>
                          <productTypeDesc>کارت نقدي - وحيديان</productTypeDesc>
                          <isActive>true</isActive>
                        </com.fanap.cms.service.valueobjects.CardGroupResponseVO>
                      </cardGroupResponseVOs>
                    </com.fanap.cms.service.valueobjects.CardGroupListResponseVO>";
        }

        public string BuildSuccessExpectedEsbResponse()
        {
            return @"{
                      ""RsCode"": 1,
                      ""IsSuccess"": true,
                      ""Message"": ""عملیات با موفقیت انجام گرفت"",
                      ""ResultData"": [
                        {
                          ""Name"": ""گروه کارت نقدي شيرين"",
                          ""Code"": ""9"",
                          ""ParentName"": ""کارت هاي الکترونيکي"",
                          ""ProductTypeDesc"": ""کارت نقدي شيرين"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""گروه کارت قسط - وحيديان"",
                          ""Code"": ""25"",
                          ""ParentName"": ""کارت هاي الکترونيکي"",
                          ""ProductTypeDesc"": ""کارت قسط - وحيديان"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""گروه تست حذف entity"",
                          ""Code"": ""35"",
                          ""ParentName"": ""کارت هاي الکترونيکي"",
                          ""ProductTypeDesc"": ""کارت نقدي(سوئيچ کارت دارد)"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""تست اعتبارسنجي"",
                          ""Code"": ""46"",
                          ""ParentName"": ""کارتهاي نقدي"",
                          ""ProductTypeDesc"": ""کارت نقدي(سوئيچ کارت دارد)"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""اعتبار2"",
                          ""Code"": ""47"",
                          ""ParentName"": ""کارت هاي الکترونيکي"",
                          ""ProductTypeDesc"": ""کارت هديه بدون مبلغ"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""6768"",
                          ""Code"": ""53"",
                          ""ParentName"": ""کارتهاي نقدي"",
                          ""ProductTypeDesc"": ""کارت نقدي(سوئيچ کارت دارد)"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""card testi"",
                          ""Code"": ""70"",
                          ""ParentName"": ""کارتهاي نقدي"",
                          ""ProductTypeDesc"": ""کارت نقدي(سوئيچ کارت دارد)"",
                          ""IsActive"": true
                        },
                        {
                          ""Name"": ""تستي رزا"",
                          ""Code"": ""72"",
                          ""ParentName"": ""کارتهاي نقدي"",
                          ""ProductTypeDesc"": ""کارت نقدي(سوئيچ کارت دارد)"",
                          ""IsActive"": false
                        },
                        {
                          ""Name"": ""گروه کارت تست حذف entity از jsp شماره ۱"",
                          ""Code"": ""84"",
                          ""ParentName"": ""کارت هاي الکترونيکي"",
                          ""ProductTypeDesc"": ""کارت نقدي(سوئيچ کارت دارد)"",
                          ""IsActive"": false
                        },
                        {
                          ""Name"": ""گروه کارت تست حذف entity از jsp شماره 2"",
                          ""Code"": ""86"",
                          ""ParentName"": ""کارت هاي الکترونيکي"",
                          ""ProductTypeDesc"": ""کارت نقدي - وحيديان"",
                          ""IsActive"": true
                        }
                      ]
                    }";
        }
    }
}