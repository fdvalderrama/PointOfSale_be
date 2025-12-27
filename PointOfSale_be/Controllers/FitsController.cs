using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointOfSale_be;
using PointOfSale_be.Models;

namespace PointOfSale_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FitsController : ControllerBase
    {
        private readonly Context _context;

        public FitsController(Context context)
        {
            _context = context;
        }

        // GET: api/Fits
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fit>>> GetFits()
        {
            return await _context.Fits.ToListAsync();
        }

        // GET: api/Fits/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Fit>> GetFit(int id)
        {
            var fit = await _context.Fits.FindAsync(id);

            if (fit == null)
            {
                return NotFound();
            }

            return fit;
        }

        // PUT: api/Fits/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFit(int id, Fit fit)
        {
            if (id != fit.Id)
            {
                return BadRequest();
            }

            _context.Entry(fit).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FitExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Fits
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Fit>> PostFit(Fit fit)
        {
            _context.Fits.Add(fit);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFit", new { id = fit.Id }, fit);
        }

        // DELETE: api/Fits/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFit(int id)
        {
            var fit = await _context.Fits.FindAsync(id);
            if (fit == null)
            {
                return NotFound();
            }

            _context.Fits.Remove(fit);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FitExists(int id)
        {
            return _context.Fits.Any(e => e.Id == id);
        }
    }
}
