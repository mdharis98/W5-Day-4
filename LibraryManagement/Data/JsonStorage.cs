
using System.Text.Json;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class JsonStorage
    {
        private readonly string _filePath = "library.json";
        public List<Book> Books { get; set; } = new();
        public List<Author> Authors { get; set; } = new();
        public List<Genre> Genres { get; set; } = new();

        public JsonStorage()
        {
            LoadData();
        }

        private void LoadData()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                var data = JsonSerializer.Deserialize<JsonStorage>(json);
                if (data != null)
                {
                    Books = data.Books;
                    Authors = data.Authors;
                    Genres = data.Genres;
                }
            }
        }

        private void SaveData()
        {
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        // CRUD methods for Books
        public void AddBook(Book book)
        {
            book.BookId = Books.Count > 0 ? Books.Max(b => b.BookId) + 1 : 1;
            Books.Add(book);
            SaveData();
        }

        public void UpdateBook(Book book)
        {
            var existing = Books.FirstOrDefault(b => b.BookId == book.BookId);
            if (existing != null)
            {
                existing.Title = book.Title;
                existing.AuthorId = book.AuthorId;
                existing.Genres = book.Genres;
                SaveData();
            }
        }

        public void DeleteBook(int id)
        {
            var book = Books.FirstOrDefault(b => b.BookId == id);
            if (book != null)
            {
                Books.Remove(book);
                SaveData();
            }
        }
    }
}
