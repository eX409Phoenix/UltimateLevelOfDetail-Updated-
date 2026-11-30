using System;
using System.Linq;
using System.IO;
using System.Xml.Serialization;
using ColossalFramework.IO;
using UnityEngine;

namespace TrueLodToggler
{
    public abstract class Configuration<C> where C : class, new()
    {
        private static C instance;

        public static C Load()
        {
            if (instance == null)
            {
                var configPath = GetConfigPath();
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(C));
                try
                {
                    if (File.Exists(configPath))
                    {
                        using (StreamReader streamReader = new StreamReader(configPath))
                        {
                            instance = xmlSerializer.Deserialize(streamReader) as C;
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            return instance ?? (instance = new C());
        }

        public static C Reset()
        {
            instance = new C();
            Save();
            return instance;
        }

        public static void Save()
        {
            if (instance == null) return;

            try
            {
                SerializeToFile(instance, GetConfigPath());
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        public static void SaveBackup(string fileName)
        {
            SerializeToFile(Load(), Path.Combine(DataLocation.localApplicationData, fileName));
        }

        public static C RestoreBackup(string fileName)
        {
            var backupPath = Path.Combine(DataLocation.localApplicationData, fileName);
            if (!File.Exists(backupPath))
            {
                throw new FileNotFoundException("No settings backup was found.", backupPath);
            }

            C restoredConfiguration;
            var xmlSerializer = new XmlSerializer(typeof(C));
            using (var streamReader = new StreamReader(backupPath))
            {
                restoredConfiguration = xmlSerializer.Deserialize(streamReader) as C;
            }

            if (restoredConfiguration == null)
            {
                throw new InvalidDataException("The settings backup did not contain a valid configuration.");
            }

            SerializeToFile(restoredConfiguration, GetConfigPath());
            instance = restoredConfiguration;
            return instance;
        }

        private static void SerializeToFile(C configuration, string path)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var xmlSerializer = new XmlSerializer(typeof(C));
            var noNamespaces = new XmlSerializerNamespaces();
            noNamespaces.Add("", "");
            using (var streamWriter = new StreamWriter(path))
            {
                xmlSerializer.Serialize(streamWriter, configuration, noNamespaces);
            }
        }

        private static string GetConfigPath()
        {
            var configPathAttribute = typeof(C).GetCustomAttributes(typeof(ConfigurationPathAttribute), true)
                .FirstOrDefault() as ConfigurationPathAttribute;

            if (configPathAttribute != null)
            {
                return Path.Combine(DataLocation.localApplicationData, configPathAttribute.Value);
            }
            else
            {
                Debug.LogError("ConfigurationPath attribute missing in " + typeof(C).Name);
                return Path.Combine(DataLocation.localApplicationData, typeof(C).Name + ".xml");
            }
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class ConfigurationPathAttribute : Attribute
    {
        public ConfigurationPathAttribute(string value)
        {
            Value = value;
        }

        public string Value { get; private set; }
    }
}