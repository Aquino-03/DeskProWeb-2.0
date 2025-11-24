namespace DeskProWeb.Models
{
	public class AtualizarPerfilModel
	{
		public int UsuarioId { get; set; }
		public string Nome { get; set; }
		public string? NovaSenha { get; set; } // Deixamos aqui caso queira usar no futuro
	}
}