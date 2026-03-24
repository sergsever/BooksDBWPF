using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksDbWPF.Models
{
	public class BooksContext : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			string? connection = ConfigurationManager.AppSettings["posgres"];
			optionsBuilder.UseNpgsql(connection);
			//base.OnConfiguring(optionsBuilder);
		}
		protected override void OnModelCreating(ModelBuilder builder)
		{
			builder.Entity<Author>()
				.Property(a => a.Name).IsRequired();
			builder.Entity<Genre>()
				.Property(a => a.Title).IsRequired();
			builder.Entity<Book>()
				.Property(g => g.Title).IsRequired();
		}
	}
}
