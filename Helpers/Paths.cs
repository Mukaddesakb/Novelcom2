using System.IO;

namespace NovelCom2.Helpers
{
    public static class Paths
    {
        public static string DataFolder =>
            Path.Combine(Directory.GetCurrentDirectory(), "Data");

        public static string UsersPath =>
            Path.Combine(DataFolder, "users.json");

        public static string BooksPath =>
            Path.Combine(DataFolder, "books.json");

        public static string CommentsPath =>
            Path.Combine(DataFolder, "comments.json");
    }
}
