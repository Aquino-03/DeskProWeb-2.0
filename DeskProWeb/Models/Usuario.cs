using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeskProWeb.Models
{
	[Table("Usuarios")] // Nome da tabela no banco
	public class Usuario
	{
		[Key] // Diz que este é o ID único
		public int Id { get; set; }

		[Required(ErrorMessage = "O nome é obrigatório")]
		public string Nome { get; set; }

		[Required(ErrorMessage = "O e-mail é obrigatório")]
		public string Email { get; set; }

		[Required(ErrorMessage = "A senha é obrigatória")]
		public string Senha { get; set; }

		public string Empresa { get; set; }

		// Define se é Admin ou Funcionário (opcional, bom ter)
		public string TipoUsuario { get; set; } // Ex: "Admin", "Funcionario"
	}
}