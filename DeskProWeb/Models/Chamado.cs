using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeskProWeb.Models
{
	[Table("Chamados")]
	public class Chamado
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public string Assunto { get; set; }

		[Required]
		public string Descricao { get; set; }

		public string? Anexo { get; set; } // Guardaremos apenas o nome do arquivo por enquanto

		public DateTime DataAbertura { get; set; } = DateTime.Now; // Preenche a hora sozinho

		public string Status { get; set; } = "Aberto"; // Padrão inicial
		public string? Resolucao { get; set; } // Aqui vai a resposta do técnico
		public DateTime? DataFechamento { get; set; } // Para saber quando acabou

		// Relacionamento: Um chamado pertence a um Usuário
		public int UsuarioId { get; set; }
		public Usuario? Usuario { get; set; }
	}
}