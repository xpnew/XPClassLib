using System;
using Newtonsoft.Json.Linq;

namespace XP.Util.Json
{


    public static class StringExtensions
    { 

        public static string GetString(this string str)
        {
            return str + "ooo";
        }
    }


    public static class JObjectExtensions
    {
        /// <summary>
        /// 安全获取 JObject 的属性值，避免 RuntimeBinderException
        /// </summary>
        /// <typeparam name="T">期望返回的类型</typeparam>
        /// <param name="obj">JObject 对象</param>
        /// <param name="propertyName">属性名</param>
        /// <param name="defaultValue">找不到时的默认值</param>
        /// <returns>转换后的属性值或默认值</returns>
        public static T Get<T>(this JObject obj, string propertyName, T defaultValue = default(T))
        {
            // 1. 判空处理
            if (obj == null) return defaultValue;

            // 2. 直接使用 JObject 原生的 TryGetValue
            if (obj.TryGetValue(propertyName, out JToken token))
            {
                // 3. 如果 JSON 中显式传了 null，返回默认值
                if (token == null || token.Type == JTokenType.Null)
                {
                    return defaultValue;
                }

                // 4. 利用 JToken 强大的 ToObject 进行安全类型转换
                try
                {
                    return token.ToObject<T>();
                }
                catch
                {
                    // 如果类型转换失败（例如把 "abc" 转成 int），返回默认值
                    return defaultValue;
                }
            }

            // 5. 如果字典里没有这个键，返回默认值
            return defaultValue;
        }
    }
}