using Newtonsoft.Json;
using NovelCom2.Models;
using System.Collections.Generic;
using System.IO;

namespace NovelCom2.Services
{
    public class Database
    {
        // ❌ = new();
        // ✅ C# 7.3 uyumlu
        public List<User> Users { get; set; } = new List<User>();
        public List<Book> Books { get; set; } = new List<Book>();
    }

    public class JsonDataService
    {
        private const string PATH = "Data/database.json";

        public Database Load()
        {
            if (!File.Exists(PATH))
            {
                // ❌ return new();
                return new Database();
            }

            return JsonConvert.DeserializeObject<Database>(
                File.ReadAllText(PATH));
        }

        public void Save(Database db)
        {
            File.WriteAllText(
                PATH,
                JsonConvert.SerializeObject(db, Formatting.Indented));
        }
    }
}
