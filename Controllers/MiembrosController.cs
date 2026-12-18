using ClubesDeportivos.Data;
using ClubesDeportivos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace ClubesDeportivos.Controllers;

public class MiembrosController(ClubesContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var miembros = await db.Miembros.AsNoTracking().Include(miembro => miembro.Club)
            .OrderBy(miembro => miembro.Apellido).ThenBy(miembro => miembro.Nombre)
            .ToListAsync();
        return View(miembros);
    }

    public async Task<IActionResult> Detalles(int id)
    {
        var miembro = await BuscarConClub(id);
        return miembro is null ? NotFound() : View(miembro);
    }

    public async Task<IActionResult> Crear()
    {
        await CargarClubes();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear([Bind("Nombre,Apellido,Email,Telefono,ClubId")] Miembro miembro)
    {
        await ValidarClub(miembro.ClubId);
        if (!ModelState.IsValid)
        {
            await CargarClubes();
            return View(miembro);
        }

        db.Miembros.Add(miembro);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException
            { ErrorCode: MySqlErrorCode.NoReferencedRow2 })
        {
            ModelState.AddModelError(nameof(Miembro.ClubId), "El club seleccionado ya no está disponible.");
            await CargarClubes();
            return View(miembro);
        }

        TempData["Mensaje"] = "Miembro registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var miembro = await db.Miembros.FindAsync(id);
        if (miembro is null)
            return NotFound();

        await CargarClubes();
        return View(miembro);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id,
        [Bind("Nombre,Apellido,Email,Telefono,ClubId")] Miembro datos)
    {
        var miembro = await db.Miembros.FindAsync(id);
        if (miembro is null)
            return NotFound();

        datos.MiembroId = id;
        await ValidarClub(datos.ClubId);
        if (!ModelState.IsValid)
        {
            await CargarClubes();
            return View(datos);
        }

        miembro.Nombre = datos.Nombre;
        miembro.Apellido = datos.Apellido;
        miembro.Email = datos.Email;
        miembro.Telefono = datos.Telefono;
        miembro.ClubId = datos.ClubId;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException
            { ErrorCode: MySqlErrorCode.NoReferencedRow2 })
        {
            ModelState.AddModelError(nameof(Miembro.ClubId), "El club seleccionado ya no está disponible.");
            await CargarClubes();
            return View(datos);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Miembro actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Eliminar(int id)
    {
        var miembro = await BuscarConClub(id);
        return miembro is null ? NotFound() : View(miembro);
    }

    [HttpPost, ActionName(nameof(Eliminar))]
    public async Task<IActionResult> ConfirmarEliminacion(int id)
    {
        var miembro = await db.Miembros.FindAsync(id);
        if (miembro is null)
            return NotFound();

        db.Miembros.Remove(miembro);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Miembro eliminado.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Miembro?> BuscarConClub(int id)
    {
        return db.Miembros.AsNoTracking().Include(miembro => miembro.Club)
            .FirstOrDefaultAsync(miembro => miembro.MiembroId == id);
    }

    private async Task CargarClubes()
    {
        var clubes = await db.Clubes.AsNoTracking()
            .OrderBy(club => club.Nombre).ThenBy(club => club.ClubId)
            .Select(club => new { club.ClubId, club.Nombre }).ToListAsync();
        ViewBag.HayClubes = clubes.Count > 0;
        ViewBag.Clubes = new SelectList(clubes, "ClubId", "Nombre");
    }

    private async Task ValidarClub(int? clubId)
    {
        if (clubId.HasValue && !await db.Clubes.AnyAsync(club => club.ClubId == clubId))
            ModelState.AddModelError(nameof(Miembro.ClubId), "El club seleccionado no existe.");
    }
}
