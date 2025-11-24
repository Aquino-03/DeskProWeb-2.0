using DeskProWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DeskProWeb.Controllers
{
	public class ChamadoController : Controller
	{
		private readonly Contexto _context;
		public ChamadoController(Contexto context)
		{
			_context = context;
		}
		// Rota: /Chamado/AbrirChamado
		public IActionResult AbrirChamado()
		{
			return View();
		}

		// Rota: /Chamado/MeusChamados
		public IActionResult MeusChamados()
		{
			return View();
		}

		// Se a IA Assistente for para o cliente, coloque aqui:
		public IActionResult IaAssistente()
		{
			return View();
		}
		// === NOVA ROTA: RECEBE OS DADOS E SALVA NO BANCO ===
		[HttpPost]
		public IActionResult Criar([FromBody] ChamadoInputModel dados)
		{
			if (dados == null || string.IsNullOrEmpty(dados.Assunto))
			{
				return Json(new { success = false, message = "Preencha o assunto e descrição." });
			}

			try
			{
				var novoChamado = new Chamado
				{
					Assunto = dados.Assunto,
					Descricao = dados.Descricao,
					UsuarioId = dados.UsuarioId,
					Status = "Aberto",
					DataAbertura = DateTime.Now
				};

				_context.Chamados.Add(novoChamado);
				_context.SaveChanges();

				return Json(new { success = true, message = "Chamado aberto com sucesso! ID: " + novoChamado.Id });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "Erro ao salvar: " + ex.Message });
			}
		}
		// Rota: /Chamado/ListarPorUsuario?userId=1
		[HttpGet]
		public IActionResult ListarPorUsuario(int userId)
		{
			var lista = _context.Chamados
				.Where(c => c.UsuarioId == userId)
				.OrderByDescending(c => c.DataAbertura)
				.Select(c => new
				{
					id = c.Id,
					assunto = c.Assunto,
					descricao = c.Descricao,
					dataAbertura = c.DataAbertura,
					status = c.Status,
					anexo = c.Anexo,

					// === AQUI ESTÃO OS CAMPOS NOVOS QUE FALTAVAM ===
					resolucao = c.Resolucao,
					dataFechamento = c.DataFechamento
				})
				.ToList();

			return Json(lista);
		}
		public class IARequest
		{
			public string Message { get; set; }
		}

		[HttpPost]
		public async Task<IActionResult> GerarRespostaIA([FromBody] IARequest request)
		{
			if (string.IsNullOrEmpty(request.Message))
			{
				return Json(new { success = false, message = "Mensagem vazia." });
			}

			// COLOQUE SUA API KEY AQUI
			string apiKey = "AIzaSyCVAkRrFFx4w6scLL3uiY8jaU6KeG1KXWE";

			// MUDANÇA: Usando a versão Gemini 2.5 Flash (Estável e Rápida)
			string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

			// Monta o corpo para o Gemini
			var payload = new
			{
				contents = new[]
				{
					new {
						role = "user",
						parts = new[] {
							new { text = "Você é um assistente técnico de TI da empresa DeskPro. Responda de forma curta e prestativa. O usuário perguntou: " + request.Message }
						}
					}
				}
			};

			string jsonPayload = JsonSerializer.Serialize(payload);
			var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

			using (var httpClient = new HttpClient())
			{
				var response = await httpClient.PostAsync(url, content);

				if (response.IsSuccessStatusCode)
				{
					var jsonResponse = await response.Content.ReadAsStringAsync();

					// Aqui fazemos um parse "sujo" só para pegar o texto rápido.
					// O ideal seria criar classes para a resposta do Gemini, mas assim funciona:
					using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
					{
						try
						{
							string respostaTexto = doc.RootElement
								.GetProperty("candidates")[0]
								.GetProperty("content")
								.GetProperty("parts")[0]
								.GetProperty("text")
								.GetString();

							return Json(new { success = true, reply = respostaTexto });
						}
						catch
						{
							return Json(new { success = false, message = "Erro ao ler resposta da IA." });
						}
					}
				}
				else
				{
					var erroGoogle = await response.Content.ReadAsStringAsync();
					return Json(new { success = false, message = $"Erro Google ({response.StatusCode}): {erroGoogle}" });
				}
			}
			}
		// Rota: /Chamado/ListarTodos (Para o Painel do Técnico)
		[HttpGet]
		public IActionResult ListarTodos()
		{
			// Busca TODOS os chamados e inclui os dados do Dono (Usuario)
			var lista = _context.Chamados
				.Include(c => c.Usuario) // Faz o JOIN com a tabela Usuarios
				.OrderByDescending(c => c.DataAbertura)
				.Select(c => new
				{
					id = c.Id,
					assunto = c.Assunto,
					descricao = c.Descricao,
					dataAbertura = c.DataAbertura,
					status = c.Status,
					anexo = c.Anexo,
					resolucao = c.Resolucao,
					// Pega o nome do cliente (ou "Desconhecido" se for nulo)
					nomeCliente = c.Usuario != null ? c.Usuario.Nome : "Desconhecido",
					emailCliente = c.Usuario != null ? c.Usuario.Email : ""
				})
				.ToList();

			return Json(lista);
		}
	}
	}
