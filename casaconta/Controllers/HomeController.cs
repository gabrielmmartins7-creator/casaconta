
using casaconta.Data;
using casaconta.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace casaconta.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        public IActionResult Cadastro()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public async Task<IActionResult> Painel()
        {
            var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var inicioProximoMes = inicioMes.AddMonths(1);

            var lancamentos = _context.Lancamentos.Where(l =>
                l.DataLancamento >= inicioMes &&
                l.DataLancamento < inicioProximoMes
            );

            ViewBag.TotalDespesas = await lancamentos
                .SumAsync(l => (decimal?)l.Valor) ?? 0;

            ViewBag.DespesasPagas = await lancamentos
                .Where(l => l.Pago)
                .SumAsync(l => (decimal?)l.Valor) ?? 0;

            ViewBag.DespesasPendentes = await lancamentos
                .Where(l => !l.Pago)
                .SumAsync(l => (decimal?)l.Valor) ?? 0;

            ViewBag.GastosPorMorador = await lancamentos
    .GroupBy(l => l.Usuario.Nome)
    .Select(g => new
    {
        Nome = g.Key,
        Total = g.Sum(l => l.Valor)
    })
    .OrderByDescending(g => g.Total)
    .ToListAsync();

            return View();
        }
    }
}
