
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using semana2clase2.Models;
using semana2clase2.Data;

public class VehiculojeController : Controller
{
    private readonly ApplicationDbContext _context;

    public VehiculojeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VEHICULOJEMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Vehiculos.ToListAsync());
    }

    // GET: VEHICULOJEMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculojemodel = await _context.Vehiculos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vehiculojemodel == null)
        {
            return NotFound();
        }

        return View(vehiculojemodel);
    }

    // GET: VEHICULOJEMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VEHICULOJEMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Marca,Modelo,Placa,Anio_Fabricacion,Kilometraje")] VehiculojeModel vehiculojemodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vehiculojemodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(vehiculojemodel);
    }

    // GET: VEHICULOJEMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculojemodel = await _context.Vehiculos.FindAsync(id);
        if (vehiculojemodel == null)
        {
            return NotFound();
        }
        return View(vehiculojemodel);
    }

    // POST: VEHICULOJEMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Marca,Modelo,Placa,Anio_Fabricacion,Kilometraje")] VehiculojeModel vehiculojemodel)
    {
        if (id != vehiculojemodel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vehiculojemodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehiculojeModelExists(vehiculojemodel.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(vehiculojemodel);
    }

    // GET: VEHICULOJEMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculojemodel = await _context.Vehiculos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vehiculojemodel == null)
        {
            return NotFound();
        }

        return View(vehiculojemodel);
    }

    // POST: VEHICULOJEMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var vehiculojemodel = await _context.Vehiculos.FindAsync(id);
        if (vehiculojemodel != null)
        {
            _context.Vehiculos.Remove(vehiculojemodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VehiculojeModelExists(int? id)
    {
        return _context.Vehiculos.Any(e => e.Id == id);
    }
}
