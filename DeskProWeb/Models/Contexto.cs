using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DeskProWeb.Models
{
	public class Contexto : DbContext
	{
		// Construtor que recebe as configurações (como a senha do banco)
		public Contexto(DbContextOptions<Contexto> options) : base(options)
		{
		}

		// Aqui definimos quais tabelas existem no banco
		public DbSet<Usuario> Usuarios { get; set; }
		public DbSet<Chamado> Chamados { get; set; }
	}
}