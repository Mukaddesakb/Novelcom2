using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using NovelCom2.Models;

namespace NovelCom2.Helpers
{
    public static class JsonCommentHelper
    {
        private static readonly string filePath = Paths.CommentsPath;

        public static void AddComment(Comment comment)
        {
            var comments = LoadComments();
            comments.Add(comment);
            SaveComments(comments);
        }

        public static List<Comment> LoadComments()
        {
            if (!File.Exists(filePath))
                return new List<Comment>();

            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Comment>>(json)
                   ?? new List<Comment>();
        }

        public static void SaveComments(List<Comment> comments)
        {
            var json = JsonConvert.SerializeObject(comments, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
