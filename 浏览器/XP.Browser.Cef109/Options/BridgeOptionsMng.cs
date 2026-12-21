using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VassasCo.Utility.ConfigHelper;
using XP.Util;
using XP.Util.Configs;
using XP.Util.Json;

namespace XP.Browser.Cef109.Options
{
    /// <summary>
    /// 配置管理器（单例）
    /// 按名称加载/保存配置，实例缓存由 ConfigFactory 内部维护
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/15 10:17:40	
    /// 
    /// </remarks>
    public sealed class BridgeOptionsMng
    {

        private static readonly BridgeOptionsMng _self = new BridgeOptionsMng();
        public static BridgeOptionsMng Self => _self;

        private BridgeOptionsMng() { }

        /// <summary>
        /// 按名称加载配置（返回 object，实际类型由 App.config 决定）
        /// 同一名称多次调用返回同一实例（ConfigFactory 内部按 Type 缓存）
        /// </summary>
        public object Load(string optionName)
        {
            Type type = ResolveType(optionName);

            MethodInfo loadMethod = typeof(ConfigFactory)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "Load" && m.IsGenericMethodDefinition);

            return loadMethod.MakeGenericMethod(type).Invoke(null, null);
        }

        /// <summary>
        /// 强类型加载
        /// </summary>
        public T Load<T>(string optionName) where T : class
        {
            return (T)Load(optionName);
        }

        /// <summary>
        /// 按名称保存配置（原子写入，带注释）
        /// </summary>
        public void Save(string optionName)
        {
            object instance = Load(optionName);
            Type type = instance.GetType();

            MethodInfo saveMethod = typeof(ConfigFactory)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "Save" && m.IsGenericMethodDefinition);

            saveMethod.MakeGenericMethod(type).Invoke(null, new[] { instance });
        }

        /// <summary>
        /// 从 JSON 字符串覆盖属性后保存（供桥接层 SaveOptions 使用）
        /// </summary>
        public void UpdateFromJson(string optionName, string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentException("json 不能为空", nameof(json));
            }

            // 先拿到 ConfigFactory 缓存里的既有实例
            object instance = Load(optionName);

            // 只覆盖 JSON 中出现的字段，其余保持原值；类型转换由 Json.NET 负责
            JsonHelper.PopulateObject(json, instance);

            // 保存的仍是同一实例，Value 不会错位
            Save(optionName);
        }

        /// <summary>
        /// 强制重新从磁盘加载（丢弃 ConfigFactory 内部缓存）
        /// </summary>
        public object Reload(string optionName)
        {
            Type type = ResolveType(optionName);

            // 清掉 ConfigFactory 内部的 _helpers 缓存
            FieldInfo helpersField = typeof(ConfigFactory)
                .GetField("_helpers", BindingFlags.NonPublic | BindingFlags.Static);

            if (helpersField?.GetValue(null) is System.Collections.IDictionary helpers)
            {
                helpers.Remove(type);
            }

            return Load(optionName);
        }

        /// <summary>
        /// 从 App.config 解析类型：key = optionName，value = "类全名,程序集名"
        /// </summary>
        private Type ResolveType(string optionName)
        {
            string cfg = ConfigReader.Self.GetKeyGroupValue("BridgeOptions", optionName);

            if (string.IsNullOrEmpty(cfg))
            {
                throw new Exception(
                    $"Run.config 的 SiteSet 中未找到配置项：{optionName}");
            }
            var arr = ArrayUtility.String2List(cfg);
            if (arr.Count != 2)
            {
                throw new Exception(
                    $"Run.config 的 SiteSet 中配置项格式错误：{optionName}");
            }
            var assemblyName = arr[1];
            var typeFullName = arr[0];

            // 1. 加载程序集
            Assembly asm = Assembly.Load(assemblyName);

            if (string.IsNullOrEmpty(typeFullName))
            {
                throw new Exception(
                    $"Run.config 的 SiteSet 中未找到配置项：{optionName}");
            }

            Type type = asm.GetType(typeFullName, true);
            if (type == null)
            {
                throw new TypeLoadException(
                    $"无法加载类型：{typeFullName}（请检查类全名与程序集名是否正确）");
            }

            return type;
        }
    }
}