
using casaconta.Data;
using casaconta.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace casaconta.Controllers;

public class CategoriaController : Controller
{
    private readonly AppDbContext _context;

    public CategoriaController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categorias = await _context.Categorias
            .OrderBy(c => c.Nome)
            .ToListAsync();

        return View(categorias);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Categoria categoria)
    {
        ModelState.Remove("Lancamentos");

        categoria.Nome = categoria.Nome.Trim();

        bool existe = await _context.Categorias
            .AnyAsync(c => c.Nome == categoria.Nome);

        if (existe)
        {
            ModelState.AddModelError("Nome", "Essa categoria já existe.");
        }

        if (ModelState.IsValid)
        {
            categoria.Ativa = true;

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarStatus(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);

        if (categoria == null)
        {
            return NotFound();
        }

        categoria.Ativa = !(categoria.Ativa ?? false);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
