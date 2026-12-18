using ClubesDeportivos.Data;
using ClubesDeportivos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace ClubesDeportivos.Controllers;

public class ClubesController(ClubesContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var clubes = await db.Clubes.AsNoTracking()
            .OrderBy(club => club.Nombre).ThenBy(club => club.ClubId)
            .ToListAsync();
        return View(clubes);
    }

    public async Task<IActionResult> Detalles(int id)
    {
        var club = await db.Clubes.FindAsync(id);
        return club is null ? NotFound() : View(club);
    }

    public IActionResult Crear() => View();

    [HttpPost]
    public async Task<IActionResult> Crear([Bind("Nombre,Deporte,Ubicacion,FechaFundacion")] Club club)
    {
        if (!ModelState.IsValid)
            return View(club);

        db.Clubes.Add(club);
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "Club registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var club = await db.Clubes.FindAsync(id);
        return club is null ? NotFound() : View(club);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id,
        [Bind("Nombre,Deporte,Ubicacion,FechaFundacion")] Club datos)
    {
        var club = await db.Clubes.FindAsync(id);
        if (club is null)
            return NotFound();

        datos.ClubId = id;
        if (!ModelState.IsValid)
            return View(datos);

        club.Nombre = datos.Nombre;
        club.Deporte = datos.Deporte;
        club.Ubicacion = datos.Ubicacion;
        club.FechaFundacion = datos.FechaFundacion;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Club actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Eliminar(int id)
    {
        var club = await db.Clubes.FindAsync(id);
        if (club is null)
            return NotFound();

        ViewBag.TieneMiembros = await db.Miembros.AnyAsync(miembro => miembro.ClubId == id);
        return View(club);
    }

    [HttpPost, ActionName(nameof(Eliminar))]
    public async Task<IActionResult> ConfirmarEliminacion(int id)
    {
        var club = await db.Clubes.FindAsync(id);
        if (club is null)
            return NotFound();

        if (await db.Miembros.AnyAsync(miembro => miembro.ClubId == id))
            return RedirectToAction(nameof(Eliminar), new { id });

        db.Clubes.Remove(club);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException
            { ErrorCode: MySqlErrorCode.RowIsReferenced2 })
        {
            // La base protege el club si se agrega un miembro durante la eliminación.
            return RedirectToAction(nameof(Eliminar), new { id });
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Club eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
