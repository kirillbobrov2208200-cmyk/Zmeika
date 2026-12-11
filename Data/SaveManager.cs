using System;
using System.IO;
using System.Xml.Serialization;

namespace Zmeika.Data
{
    /// <summary>Сохранение и загрузка данных в XML.</summary>
    public static class SaveManager
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "snake_save.xml");

        /// <summary>Загружает сохранение.</summary>
        /// <returns>Объект сохранения.</returns>
        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new SaveData();

                using (var fs = new FileStream(FilePath, FileMode.Open))
                {
                    var serializer = new XmlSerializer(typeof(SaveData));
                    var data = serializer.Deserialize(fs) as SaveData;
                    return data ?? new SaveData();
                }
            }
            catch
            {
                return new SaveData();
            }
        }

        /// <summary>Сохраняет данные.</summary>
        /// <param name="data">Объект сохранения.</param>
        public static void Save(SaveData data)
        {
            try
            {
                using (var fs = new FileStream(FilePath, FileMode.Create))
                {
                    var serializer = new XmlSerializer(typeof(SaveData));
                    serializer.Serialize(fs, data);
                }
            }
            catch
            {
                /* тихо игнорируем ошибки записи */
            }
        }
    }
}