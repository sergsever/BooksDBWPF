using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksDbWPF.Models
{
	[Table("books.author")]
	public class Author
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long id { get; set; }
		public string Name { get; set; }
	}
}
