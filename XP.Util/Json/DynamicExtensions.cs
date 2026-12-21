using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq; // 确保引用

namespace XP.Util
{


    // Dynamic扩展方法不适用于动态对象，如dynamic和ExpandoObject，因为无法确定属性的类型。
    public static class DynamicExtensions
    {
        /// <summary>
        /// 安全获取 dynamic 属性值（兼容 ExpandoObject 和 JObject）
        /// </summary>
        public static T Get<T>(this object obj, string propertyName, T defaultValue = default(T))
        {
            if (obj == null) return defaultValue;

            object rawValue = null;

            // 情况1：处理 JObject (Newtonsoft.Json)
            if (obj is JObject jObj)
            {
                if (jObj.TryGetValue(propertyName, out JToken token))
                {
                    rawValue = token;
                }
            }
            // 情况2：处理 ExpandoObject (System.Dynamic)
            else if (obj is IDictionary<string, object> dict)
            {
                if (dict.TryGetValue(propertyName, out object val))
                {
                    rawValue = val;
                }
            }
            // 情况3：处理普通的 Dictionary<string, object>
            else if (obj is Dictionary<string, object> plainDict)
            {
                if (plainDict.TryGetValue(propertyName, out object val))
                {
                    rawValue = val;
                }
            }

            // 如果没找到值，返回默认值
            if (rawValue == null) return defaultValue;

            // 类型转换逻辑
            try
            {
                var targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                // 如果是 JToken，需要特殊处理转换
                if (rawValue is JToken jToken)
                {
                    // JToken 可以直接用 ToObject 转换
                    return jToken.ToObject<T>();
                }

                // 普通对象转换
                if (rawValue.GetType() == targetType)
                {
                    return (T)rawValue;
                }

                return (T)Convert.ChangeType(rawValue, targetType);
            }
            catch
            {
                return defaultValue;
            }
        }
    }

}