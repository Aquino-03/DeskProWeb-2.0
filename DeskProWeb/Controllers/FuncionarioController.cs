using DeskProWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeskProWeb.Controllers
{
	public class FuncionarioController : Controller
	{
		private readonly Contexto _context;
		public FuncionarioController(Contexto context)
		{
			_context = context;
		}
		// Rota: /Funcionario/PainelFuncionario
		public IActionResult PainelFuncionario()
		{
			return View();
		}

		// Rota: /Funcionario/PerfilFuncionario
		public IActionResult PerfilFuncionario()
		{
			return View();
		}

		// === NOVA ROTA: Mudar status para 'Em Atendimento' ===
		[HttpPost]
		public IActionResult Atender(int id)
		{
			var chamado = _context.Chamados.Find(id);

			if (chamado == null)
			{
				return Json(new { success = false, message = "Chamado não encontrado." });
			}

			// Muda o status
			chamado.Status = "Em Atendimento";

			// Salva no banco
			_context.SaveChanges();

			return Json(new { success = true, message = "Status atualizado para Em Atendimento!" });
		}
		// DTO para receber os dados do fechamento
		public class FinalizarChamadoModel
		{
			public int ChamadoId { get; set; }
			public string Resposta { get; set; }
		}

		[HttpPost]
		public IActionResult Finalizar([FromBody] FinalizarChamadoModel dados)
		{
			var chamado = _context.Chamados.Find(dados.ChamadoId);

			if (chamado == null) return Json(new { success = false, message = "Chamado não encontrado." });

			if (string.IsNullOrEmpty(dados.Resposta)) return Json(new { success = false, message = "Escreva uma resposta para o cliente." });

			// Atualiza os dados
			chamado.Status = "Concluido";
			chamado.Resolucao = dados.Resposta;
			chamado.DataFechamento = DateTime.Now;

			_context.SaveChanges();

			return Json(new { success = true, message = "Chamado finalizado com sucesso!" });
		}
	}
}
