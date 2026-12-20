using CineNova.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Context
{
	public class MovieContext : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=BUSENUR-PC\\SQLEXPRESS01; initial catalog=AcademyCineNova; integrated security=true;trust server certificate=true");
		}

		public DbSet<Actor> Actors { get; set; }
		public DbSet<Review> Reviews { get; set; }
		public DbSet<Category> Categories { get; set; }
		public DbSet<Movie> Movies { get; set; }
	}
}
