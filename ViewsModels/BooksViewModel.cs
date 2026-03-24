using BooksDbWPF.Models;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BooksDbWPF.ModelsViews
{
	class BooksViewModel : INotifyPropertyChanged
	{
		private readonly BooksModel? model;
		public event PropertyChangedEventHandler? PropertyChanged;

		private void OnNotifyPropertyChanged(string name)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}

		public BooksViewModel(BooksModel model)
		{
			this.model = model;
		}

		public BooksViewModel() {
			if (model == null)
			{
				model = new BooksModel(new BooksContext());
			}			
		}

		public string Title { get
			{
				return this.model.CurrentBook.Title;
			} set
			{
				if (value != this.model.CurrentBook.Title)
				{
					this.model.CurrentBook.Title = value;
					OnNotifyPropertyChanged("Title");
				}
			}
		}
	public string Author
		{
			get
			{
				return this.model.CurrentBook.Author;
			}
			set
			{
				if (value != this.model.CurrentBook.Author)
				{
					this.model.CurrentBook.Author = value;
					OnNotifyPropertyChanged("Author");
				}
			}
		}

	public string Genre
		{
			get
			{
				return this.model.CurrentBook.Genre;
			}
			set
			{
				if (value != this.model.CurrentBook.Genre)
				{
					this.model.CurrentBook.Genre = value;
					OnNotifyPropertyChanged("Genre");
				}
			}
		}

		public string Description
		{
			get
			{
				return this.model.CurrentBook.Description;
			}
			set
			{
				if (value != this.model.CurrentBook.Description)
				{
					this.model.CurrentBook.Description = value;
					OnNotifyPropertyChanged("Description");
				}
			}
		}


		private void Save()
		{
			//Debug.WriteLine("Command Save\n");
			if (this.model.CurrentBook.id == 0 && !string.IsNullOrEmpty(this.Title) && !string.IsNullOrEmpty(this.Author) && !string.IsNullOrEmpty(this.Genre)) 
			{
				this.model.SaveBook(this.model.CurrentBook);
			}
			else
			{
				throw new Exception("Нужно заполнить название, автора, жанр.");
			}
		}

		public ICommand SaveCommand
		{
			get { return new DelegateCommand(Save); }
		}
	}
}
