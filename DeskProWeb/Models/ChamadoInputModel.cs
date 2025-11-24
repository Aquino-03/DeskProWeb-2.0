namespace DeskProWeb.Models
{
	public class ChamadoInputModel
	{
		public string Assunto { get; set; }
		public string Descricao { get; set; }
		public int UsuarioId { get; set; } // O Front vai mandar quem está logado
	}
}