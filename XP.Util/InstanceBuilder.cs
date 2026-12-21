using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;



namespace XP.Util
{
    public static class InstanceBuilder
    {

        public static TObject CreateInstance<TObject>(string config)
            where TObject : class
        {
            //ConfigReader Config = ConfigReader.CreateInstance();

            string IUserConfig = Conf.GetConfigItem(config);
            if (String.IsNullOrEmpty(IUserConfig))
                return null;

            string[] Arr = IUserConfig.Split(new char[] { ';', ',' });
            if (2 > Arr.Length)
                return null;

            string AssemblyName = Arr[1];
            string ClassName = Arr[0];
            Assembly asm2 = Assembly.Load(AssemblyName);
            object o = asm2.CreateInstance(ClassName);
            if (o == null)
                return null;
            if (o is TObject)
            {
                return o as TObject;
            }
            return null;
        }
        public static T CreateInterface<T>(string classNameInConfig)
        {
            var o = CreateTargetObj(classNameInConfig);
            if (o is T)
            {
                return (T)o;
            }
            return default(T);
        }
        public static object CreateTargetObj(string config)
        {
            if (String.IsNullOrEmpty(config))
                return null;

            string[] Arr = config.Split(new char[] { ';', ',' });
            if (2 > Arr.Length)
                return null;

            string AssemblyName = Arr[1];
            string ClassName = Arr[0];

            return CreateTargetObj(AssemblyName, ClassName);
        }
        public static object CreateTargetObj(string assemblyName, string className)
        {
            Assembly asm2 = Assembly.Load(assemblyName);
            object o = asm2.CreateInstance(className);
            return o;
        }
        public static TObject CreateInstance<TObject>(string assemblyName,string className)
          where TObject : class
        {
            //ConfigReader Config = ConfigReader.CreateInstance();
            Assembly asm2 = Assembly.Load(assemblyName);
            object o = asm2.CreateInstance(className);
            if (o == null)
                return null;
            if (o is TObject)
            {
                return o as TObject;
            }
            return null;
        }

        #region 带构造函数的实例创建
        /// <summary>
        /// 根据配置字符串创建目标对象实例（支持带参构造函数）
        /// 配置格式: "ClassName;AssemblyName" 或 "ClassName,AssemblyName"
        /// </summary>
        /// <param name="config">配置字符串</param>
        /// <param name="args">构造函数的参数列表</param>
        /// <returns>创建的对象实例</returns>
        public static object CreateTargetObj(string config, params object[] args)
        {
            if (string.IsNullOrEmpty(config))
                return null;

            string[] arr = config.Split(new char[] { ';', ',' });
            if (arr.Length < 2)
                return null;

            string className = arr[0].Trim();
            string assemblyName = arr[1].Trim();

            return CreateTargetObj(assemblyName, className, args);
        }

        /// <summary>
        /// 根据程序集和类名创建目标对象实例（支持带参构造函数）
        /// </summary>
        /// <param name="assemblyName">程序集名称</param>
        /// <param name="className">类的全限定名（包含命名空间）</param>
        /// <param name="args">构造函数的参数列表</param>
        /// <returns>创建的对象实例</returns>
        public static object CreateTargetObj(string assemblyName, string className, params object[] args)
        {
            if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(className))
                return null;

            try
            {
                // 1. 加载程序集
                Assembly asm = Assembly.Load(assemblyName);

                // 2. 获取类型信息 (注意：className 需要是包含命名空间的全名，例如 "MyNamespace.MyClass")
                Type type = asm.GetType(className);

                if (type == null)
                {
                    throw new TypeLoadException($"在程序集 '{assemblyName}' 中未找到类型 '{className}'");
                }

                // 3. 使用 Activator 创建实例，支持传递构造函数参数
                // Activator.CreateInstance 会自动匹配最合适的构造函数
                object instance = Activator.CreateInstance(type, args);

                return instance;
            }
            catch (Exception ex)
            {
                // 建议在实际项目中记录日志
                Console.WriteLine($"创建实例失败: {ex.Message}");
                return null;
            }
        }

        #endregion

    }
}
