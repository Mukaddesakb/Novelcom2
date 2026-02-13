using Newtonsoft.Json;
using NovelCom2.Models;
using System.Collections.Generic;
using System.IO;

namespace NovelCom2.Helpers
{
    public static class JsonHelper
    {
        private static readonly string path = "Data/users.json";

        public static List<User> LoadUsers()
        {
            if (!File.Exists(path))
                return new List<User>();

            return JsonConvert.DeserializeObject<List<User>>(
                File.ReadAllText(path));
        }

        public static void SaveUsers(List<User> users)
        {
            File.WriteAllText(
                path,
                JsonConvert.SerializeObject(users, Formatting.Indented));
        }
    }
}
