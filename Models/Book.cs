using System.Collections.Generic;
using System.Linq;

namespace NovelCom2.Models
{
    public class Book
    {
        public string Name { get; set; }
        public string Author { get; set; }

        // Kitap kategorisi
        public string Category { get; set; }

        // Kitabı ekleyen kullanıcı
        public string AddedBy { get; set; }

        // Favori / okunan / okunacak
        public bool IsFavorite { get; set; }
        public bool IsRead { get; set; }
        public bool IsToRead { get; set; }

        public List<Comment> Comments { get; set; } = new List<Comment>();

        public double AverageRating
        {
            get
            {
                if (Comments.Count == 0)
                    return 0;

                return Comments.Average(c => c.Rating);
            }
        }
    }
}
