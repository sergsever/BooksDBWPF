using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksDbWPF.Models
{
	[Table("books.genres")]
	public class Genre
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long id { get; set; }
		public string Title { get; set; }
		public Genre() { }
	}
}
