using System;
using ImovControl.Models;
using Microsoft.EntityFrameworkCore;

namespace ImovControl.Data
{
	public class DatabaseContext : DbContext
	{
		public DatabaseContext(DbContextOptions<DatabaseContext> options) : base (options)
		{
		}

		public DbSet<Estado> Estado { get; set; }
	}
}

