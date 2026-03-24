using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksDbWPF.Models
{
	[Table("books.books")]
	public class Book
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long id { get; set; }
		public string Title { get; set; }
		public string Description { get; set; }
		public string Author { get; set; }

		public string Genre { get; set; }
		public DateTime Created {  get; set; }
		public Book(long gId=0, string Title="", string Description="", string Author="") {
		this.id = gId;
			this.Title = Title;
			this.Description = Description;
			this.Author = Author;
			this.Created = DateTime.Now.ToUniversalTime(); ;
		}

		public Book() {
			this.Created = DateTime.Now.ToUniversalTime();
		}
	}
}
