//using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
//using Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels;
//using Newtonsoft.Json;

//namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.OutputRequestModels
//{
//    public class OutputAndroidConfig
//    {
//        [JsonProperty("blueLightColor")]
//        public string BlueLightColor { get; set; }

//        [JsonProperty("body")]
//        public string Body { get; set; }

//        [JsonProperty("clickAction")]
//        public string ClickAction { get; set; }

//        [JsonProperty("clickActionType")]
//        public string ClickActionType { get; set; }

//        [JsonProperty("color")]
//        public string Color { get; set; }

//        [JsonProperty("greenLightColor")]
//        public string GreenLightColor { get; set; }

//        [JsonProperty("icon")]
//        public string Icon { get; set; }

//        [JsonProperty("image")]
//        public string Image { get; set; }

//        [JsonProperty("lightOffDuration")]
//        public string LightOffDuration { get; set; }

//        [JsonProperty("lightOnDuration")]
//        public string LightOnDuration { get; set; }

//        [JsonProperty("redLightColor")]
//        public string RedLightColor { get; set; }

//        [JsonProperty("sound")]
//        public string Sound { get; set; }

//        [JsonProperty("title")]
//        public string Title { get; set; }

//        public static OutputAndroidConfig Create(InputAndroidConfig input)
//        {
//            if (input == null) return null;

//            return new OutputAndroidConfig
//            {
//                BlueLightColor = input.BlueLightColor,//CommonHelper.CalcNullObject(input.BlueLightColor),
//                Body = input.Body,//CommonHelper.CalcNullObject(input.Body),
//                ClickAction = input.ClickAction,//CommonHelper.CalcNullObject(input.ClickAction),
//                ClickActionType = input.ClickActionType,// CommonHelper.CalcNullObject(input.ClickActionType),
//                Color = input.Color,//CommonHelper.CalcNullObject(input.Color),
//                GreenLightColor = input.GreenLightColor,//CommonHelper.CalcNullObject(input.GreenLightColor),
//                Icon = input.Icon,//CommonHelper.CalcNullObject(input.Icon),
//                Image = input.Image,//CommonHelper.CalcNullObject(input.Image),
//                LightOffDuration = input.LightOffDuration,//CommonHelper.CalcNullObject(input.LightOffDuration),
//                LightOnDuration = input.LightOnDuration,//CommonHelper.CalcNullObject(input.LightOnDuration),
//                RedLightColor = input.RedLightColor,//CommonHelper.CalcNullObject(input.RedLightColor),
//                Sound = input.Sound,//CommonHelper.CalcNullObject(input.Sound),
//                Title = input.Title,//CommonHelper.CalcNullObject(input.Title)
//            };
//        }

//        //public static bool CheckIsNull(InputAndroidConfig info)
//        //{
//        //    if (info == null) return true;

//        //    return CommonHelper.CheckIsNull(info.BlueLightColor) &&
//        //            CommonHelper.CheckIsNull(info.Body) &&
//        //            CommonHelper.CheckIsNull(info.ClickAction) &&
//        //            CommonHelper.CheckIsNull(info.ClickActionType) &&
//        //            CommonHelper.CheckIsNull(info.Color) &&
//        //            CommonHelper.CheckIsNull(info.GreenLightColor) &&
//        //            CommonHelper.CheckIsNull(info.Icon) &&
//        //            CommonHelper.CheckIsNull(info.Image) &&
//        //            CommonHelper.CheckIsNull(info.LightOffDuration) &&
//        //            CommonHelper.CheckIsNull(info.LightOnDuration) &&
//        //            CommonHelper.CheckIsNull(info.RedLightColor) &&
//        //            CommonHelper.CheckIsNull(info.Sound) &&
//        //            CommonHelper.CheckIsNull(info.Title);
//        //}
//    }
//}