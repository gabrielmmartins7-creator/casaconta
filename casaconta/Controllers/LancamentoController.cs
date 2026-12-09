
using casaconta.Data;
using casaconta.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace casaconta.Controllers;

[Authorize]
public class LancamentoController : Controller
{
    private readonly AppDbContext _context;

    public LancamentoController(AppDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index(int? mes, int? ano, int? categoriaId)
    {
        var lancamentos = _context.Lancamentos
            .Include(l => l.Categoria)
            .Include(l => l.Usuario)
            .AsQueryable();

        // Cliente visualiza somente seus lançamentos.
        if (!User.IsInRole("Admin"))
        {
            var usuarioId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            lancamentos = lancamentos.Where(l => l.UsuarioId == usuarioId);
        }

        if (mes.HasValue)
            lancamentos = lancamentos.Where(l => l.DataLancamento.Month == mes.Value);

        if (ano.HasValue)
            lancamentos = lancamentos.Where(l => l.DataLancamento.Year == ano.Value);

        if (categoriaId.HasValue)
            lancamentos = lancamentos.Where(l => l.CategoriaId == categoriaId.Value);

        ViewBag.Categorias = new SelectList(
            _context.Categorias.OrderBy(c => c.Nome),
            "Id",
            "Nome"
        );

        ViewBag.Mes = mes;
        ViewBag.Ano = ano;
        ViewBag.CategoriaId = categoriaId;

        return View(await lancamentos
            .OrderByDescending(l => l.DataLancamento)
            .ToListAsync());
    }


    public IActionResult Create()
    {
        ViewBag.Categorias = new SelectList(
            _context.Categorias.Where(c => c.Ativa == true),
            "Id", "Nome"
        );

        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Lancamento lancamento)
    {
        ModelState.Remove("Categoria");
        ModelState.Remove("Usuario");

        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out int usuarioId))
        {
            return Unauthorized();
        }

        if (lancamento.Valor <= 0)
        {
            ModelState.AddModelError("Valor", "O valor deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(lancamento.Descricao))
        {
            ModelState.AddModelError("Descricao", "A descrição é obrigatória.");
        }

        if (await _context.Categorias.FindAsync(lancamento.CategoriaId) == null)
        {
            ModelState.AddModelError("CategoriaId", "Selecione uma categoria válida.");
        }

        if (ModelState.IsValid)
        {
            lancamento.UsuarioId = usuarioId;

            _context.Lancamentos.Add(lancamento);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categorias = new SelectList(
            _context.Categorias.Where(c => c.Ativa == true),
            "Id", "Nome", lancamento.CategoriaId
        );

        return View(lancamento);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarComoPago(int id)
    {
        var lancamento = await _context.Lancamentos.FindAsync(id);

        if (lancamento == null)
        {
            return NotFound();
        }

        lancamento.Pago = true;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var lancamento = await _context.Lancamentos.FindAsync(id);

        if (lancamento == null)
        {
            return NotFound();
        }

        _context.Lancamentos.Remove(lancamento);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var lancamento = await _context.Lancamentos.FindAsync(id);

        if (lancamento == null)
        {
            return NotFound();
        }

        ViewBag.Categorias = new SelectList(
            _context.Categorias.Where(c => c.Ativa == true),
            "Id", "Nome", lancamento.CategoriaId
        );

        return View(lancamento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Lancamento lancamento)
    {
        ModelState.Remove("Categoria");
        ModelState.Remove("Usuario");
        if (id != lancamento.Id)
        {
            return NotFound();
        }

        if (lancamento.Valor <= 0)
        {
            ModelState.AddModelError("Valor", "O valor deve ser maior que zero.");
        }

        if (ModelState.IsValid)
        {
            var registro = await _context.Lancamentos.FindAsync(id);

            if (registro == null)
            {
                return NotFound();
            }

            registro.Descricao = lancamento.Descricao;
            registro.Valor = lancamento.Valor;
            registro.DataLancamento = lancamento.DataLancamento;
            registro.CategoriaId = lancamento.CategoriaId;
            registro.Pago = lancamento.Pago;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categorias = new SelectList(
            _context.Categorias.Where(c => c.Ativa == true),
            "Id", "Nome", lancamento.CategoriaId
        );

        return View(lancamento);
    }

}
