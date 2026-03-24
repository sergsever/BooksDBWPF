using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksDbWPF.Models
{
	internal class BooksModel
	{
		private readonly BooksContext dbcontext;

		public BooksModel(BooksContext dbcontext)
		{
			this.dbcontext = dbcontext;
			this.CurrentBook = new Book();
		}

		public void SaveBook(Book book)
		{
			if (!dbcontext.Set<Author>().Any(a => a.Name == book.Author))
			{
				Author author = new Author();
				author.Name = book.Author;
				dbcontext.Set<Author>().Add(author);
				dbcontext.SaveChanges();
			}

			if (!dbcontext.Set<Genre>().Any(g => g.Title == book.Genre))
			{
				Genre genre = new Genre();
				genre.Title = book.Genre;
				dbcontext.Set<Genre>().Add(genre);
				dbcontext.SaveChanges();
			}
			dbcontext.Set<Book>().Add(book);
			dbcontext.SaveChanges();
			Debug.WriteLine("New book id: " + book.id);
				
		}

		

		public Book CurrentBook { get; set; }

	}
}
