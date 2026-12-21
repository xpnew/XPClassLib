using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XP.Util.Json
{
    /// <summary>
    /// 动态对象解析 DynamicAnalyze 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/5 21:21:58	
    /// 
    /// </remarks>
    public class DynamicAnalyze
    {
        /// <summary>
        /// 安全获取 dynamic 属性值（兼容 ExpandoObject 和 JObject）
        /// </summary>
        public static T Get<T>(dynamic obj, string propertyName, T defaultValue = default(T))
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
