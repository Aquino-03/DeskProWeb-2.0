using DeskProWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskProWeb.Controllers 
{
	public class AcessoController : Controller
	{
		private readonly Contexto _context;

		// Esse é o construtor que "injeta" o banco de dados
		public AcessoController(Contexto context)
		{
			_context = context;
		}

		// Rota: /Acesso/Login
		public IActionResult Login()
		{
			return View();
		}

		// Rota: /Acesso/Register
		public IActionResult Register()
		{
			return View();
		}

		// Rota: /Acesso/LoginFuncionario
		// Importante: O arquivo na pasta Views deve se chamar LoginFuncionario.cshtml
		public IActionResult LoginFuncionario()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Registrar([FromBody] RegistroModel dados)
		{
			// 1. Validação básica
			if (dados == null || string.IsNullOrEmpty(dados.Email) || string.IsNullOrEmpty(dados.Password))
			{
				return Json(new { success = false, message = "Dados incompletos." });
			}

			// 2. Verifica se o e-mail já existe no banco
			// (Usamos o _context que já configuramos antes)
			if (_context.Usuarios.Any(u => u.Email == dados.Email))
			{
				return Json(new { success = false, message = "Este e-mail já está cadastrado!" });
			}

			// 3. Cria o novo Usuário
			var novoUsuario = new Usuario
			{
				Nome = dados.Name,
				Empresa = dados.Empresa,
				Email = dados.Email,
				Senha = dados.Password, // Em produção real, deveríamos criptografar isso!
				TipoUsuario = "Cliente" // Define um padrão
			};

			// 4. Salva no SQL Server
			try
			{
				_context.Usuarios.Add(novoUsuario);
				_context.SaveChanges();

				return Json(new { success = true, message = "Conta criada com sucesso!" });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "Erro ao salvar no banco: " + ex.Message });
			}
		}
		[HttpPost]
		public IActionResult ValidarLogin([FromBody] LoginModel dados)
		{
			// 1. Validação simples se veio vazio
			if (dados == null || string.IsNullOrEmpty(dados.Email) || string.IsNullOrEmpty(dados.Senha))
			{
				return Json(new { success = false, message = "Por favor, preencha e-mail e senha." });
			}

			// 2. Busca no Banco de Dados
			// Procura um usuário que tenha EXATAMENTE aquele e-mail E aquela senha
			var usuarioEncontrado = _context.Usuarios
				.FirstOrDefault(u => u.Email == dados.Email && u.Senha == dados.Senha);

			// 3. Verifica se achou alguém
			if (usuarioEncontrado != null)
			{
				// ACHOU! Retorna sucesso e os dados para o navegador salvar na sessão
				return Json(new
				{
					success = true,
					message = "Login realizado com sucesso!",
					user = new
					{
						// Enviamos apenas o necessário para o Front-End
						id = usuarioEncontrado.Id,
						name = usuarioEncontrado.Nome, // O JavaScript espera 'name'
						email = usuarioEncontrado.Email,
						empresa = usuarioEncontrado.Empresa,
						tipo = usuarioEncontrado.TipoUsuario
					}
				});
			}
			else
			{
				// NÃO ACHOU (E-mail ou senha errados)
				return Json(new { success = false, message = "E-mail ou senha inválidos." });
			}
		}
	}
}