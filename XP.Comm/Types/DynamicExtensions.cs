using System;
using System.Collections.Generic;
using System.Dynamic;

public static class DynamicExtensions
{
    /// <summary>
    /// 安全获取 dynamic (ExpandoObject) 的属性值，避免 RuntimeBinderException
    /// </summary>
    /// <typeparam name="T">期望返回的类型</typeparam>
    /// <param name="obj">dynamic 对象</param>
    /// <param name="propertyName">属性名</param>
    /// <param name="defaultValue">找不到时的默认值</param>
    /// <returns>转换后的属性值或默认值</returns>
    public static T Get<T>(this object obj, string propertyName, T defaultValue = default(T))
    {
        // 1. 判空处理
        if (obj == null) return defaultValue;

        // 2. 尝试将 dynamic 对象转为字典接口
        // ExpandoObject 实现了 IDictionary<string, object>
        var dict = obj as IDictionary<string, object>;

        // 3. 检查字典是否存在，且是否包含该键
        if (dict != null && dict.TryGetValue(propertyName, out object value))
        {
            // 4. 处理 null 值的情况
            if (value == null) return defaultValue;

            // 5. 尝试进行安全的类型转换
            try
            {
                // 处理可空类型 (如 int? 转为 int)
                var targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                // 如果类型已经匹配，直接返回
                if (value.GetType() == targetType)
                {
                    return (T)value;
                }

                // 使用 Convert 进行基础类型转换 (如 long 转 int, string 转 int 等)
                return (T)Convert.ChangeType(value, targetType);
            }
            catch
            {
                // 转换失败（例如把 "abc" 转成 int），返回默认值
                return defaultValue;
            }
        }

        // 6. 如果字典里没有这个键，返回默认值
        return defaultValue;
    }
}