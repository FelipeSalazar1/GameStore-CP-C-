using GameStoreMVC.Interfaces;
using GameStoreMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameStoreMVC.Controllers
{
    [Authorize]
    public class GameController : Controller
    {
        private readonly IGameRepositorio _gameRepositorio;

        public GameController(IGameRepositorio gameRepositorio)
        {
            _gameRepositorio = gameRepositorio;
        }

        public IActionResult Index()
        {
            var games = _gameRepositorio.ListarTodos();
            return View(games);
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Criar(Game game)
        {
            if (!ModelState.IsValid)
            {
                return View(game);
            }

            _gameRepositorio.Cadastrar(game);
            TempData["Sucesso"] = "Jogo cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var game = _gameRepositorio.BuscarPorId(id);
            if (game == null)
            {
                return NotFound();
            }
            return View(game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Game game)
        {
            if (!ModelState.IsValid)
            {
                return View(game);
            }

            _gameRepositorio.Editar(game);
            TempData["Sucesso"] = "Jogo atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Excluir(int id)
        {
            _gameRepositorio.Excluir(id);
            TempData["Sucesso"] = "Jogo removido com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
