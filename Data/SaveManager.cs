using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Zmeika.Data;

namespace Zmeika.Data
{
    /// <summary>Сохранение и загрузка данных в JSON.</summary>
    public static class SaveManager
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "snake_save.json");

        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        /// <summary>Загружает сохранение.</summary>
        /// <returns>Объект сохранения.</returns>
        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new SaveData();
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<SaveData>(json, Options) ?? new SaveData();
            }
            catch { return new SaveData(); }
        }

        /// <summary>Сохраняет данные.</summary>
        /// <param name="data">Объект сохранения.</param>
        public static void Save(SaveData data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, Options);
                File.WriteAllText(FilePath, json);
            }
            catch { /* тихо */ }
        }
    }

}