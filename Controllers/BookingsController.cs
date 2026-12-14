
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using wkd_adventure.Data;
using wkd_adventure.Models;

public class BookingsController : Controller
{
    private const string DefaultAdventureType = "Risky Rollercoaster";
    private readonly wkd_adventureContext _context;

    private async Task PopulateAdventureTypesAsync(string? selected = null)
    {
        var names = await _context.AdventureType
            .AsNoTracking()
            .Select(a => a.Name)
            .OrderBy(name => name == DefaultAdventureType ? 0 : 1)
            .ThenBy(name => name)
            .ToListAsync();

        ViewBag.AdventureTypes = new SelectList(names, selected);
    }

    public BookingsController(wkd_adventureContext context)
    {
        _context = context;
    }


    // adding  additional helpers.
    private static string BuildAdventureImagePath(string name)
    {
        var slug = string.Concat(name.Trim().ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-'));

        while (slug.Contains("--"))
        {
            slug = slug.Replace("--", "-");
        }

        return $"~/images/adventures/{slug.Trim('-')}.jpg";
    }

    private async Task<List<AdventureOptionViewModel>> GetAdventureOptionsAsync()
    {
        var adventures = await _context.AdventureType
            .AsNoTracking()
            .OrderBy(a => a.Name == DefaultAdventureType ? 0 : 1)
            .ThenBy(a => a.Name)
            .ToListAsync();

        return adventures
            .Select(a => new AdventureOptionViewModel
            {
                Name = a.Name,
                Description = a.Description,
                Price = a.Price,
                ImagePath = BuildAdventureImagePath(a.Name)
            })
            .ToList();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>




    // GET: BOOKINGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Booking.ToListAsync());
    }

    // GET: BOOKINGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Booking
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // GET: Bookings/Create
    public async Task<IActionResult> Create(string? adventureType)
    {
        var options = await GetAdventureOptionsAsync();

        if (string.IsNullOrWhiteSpace(adventureType))
        {
            return View("SelectAdventure", options);
        }

        var matched = options.FirstOrDefault(o =>
            string.Equals(o.Name, adventureType.Trim(), StringComparison.OrdinalIgnoreCase));

        if (matched == null)
        {
            return View("SelectAdventure", options);
        }

        var now = DateTime.Now;
        var defaultBookingDate = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

        ViewBag.SelectedAdventureImage = matched.ImagePath;

        return View(new Booking
        {
            AdventureType = matched.Name,
            BookingDate = defaultBookingDate,
            Price = matched.Price
        });
    }


    // POST: Bookings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CustomerName,CustomerEmail,CustomerPhone,BookingDate,AdventureType,Price")] Booking booking)
    {
        var options = await GetAdventureOptionsAsync();
        var matched = options.FirstOrDefault(o =>
            string.Equals(o.Name, booking.AdventureType?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (matched == null)
        {
            return View("SelectAdventure", options);
        }

        booking.AdventureType = matched.Name;

        if (ModelState.IsValid)
        {
            _context.Add(booking);
            await _context.SaveChangesAsync();
            TempData["BookingConfirmation"] = $"Booking received for {booking.AdventureType}.";
            return RedirectToAction("Index", "Home");
        }
        else if (!ModelState.IsValid)
        {
            Console.WriteLine("ModelState is invalid. Errors:");
           
        }

        ViewBag.SelectedAdventureImage = matched.ImagePath;
        return View(booking);
    }

    // GET: BOOKINGS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Booking.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        await PopulateAdventureTypesAsync(booking.AdventureType);
        return View(booking);
    }

    // POST: BOOKINGS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CustomerName,CustomerEmail,CustomerPhone,BookingDate,AdventureType,Price")] Booking booking)
    {
        if (id != booking.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.Id))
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

        await PopulateAdventureTypesAsync(booking.AdventureType);
        return View(booking);
    }

    // GET: BOOKINGS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Booking
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: BOOKINGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var booking = await _context.Booking.FindAsync(id);
        if (booking != null)
        {
            _context.Booking.Remove(booking);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int? id)
    {
        return _context.Booking.Any(e => e.Id == id);
    }
}
