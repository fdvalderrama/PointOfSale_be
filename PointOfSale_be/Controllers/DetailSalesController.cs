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
    public class DetailSalesController : ControllerBase
    {
        private readonly Context _context;

        public DetailSalesController(Context context)
        {
            _context = context;
        }

        // GET: api/DetailSales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetailSale>>> GetDetailSales()
        {
            return await _context.DetailSales.ToListAsync();
        }

        // GET: api/DetailSales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DetailSale>> GetDetailSale(int id)
        {
            var detailSale = await _context.DetailSales.FindAsync(id);

            if (detailSale == null)
            {
                return NotFound();
            }

            return detailSale;
        }

        // PUT: api/DetailSales/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDetailSale(int id, DetailSale detailSale)
        {
            if (id != detailSale.Id)
            {
                return BadRequest();
            }

            _context.Entry(detailSale).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetailSaleExists(id))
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

        // POST: api/DetailSales
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DetailSale>> PostDetailSale(DetailSale detailSale)
        {
            _context.DetailSales.Add(detailSale);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetailSale", new { id = detailSale.Id }, detailSale);
        }

        // DELETE: api/DetailSales/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDetailSale(int id)
        {
            var detailSale = await _context.DetailSales.FindAsync(id);
            if (detailSale == null)
            {
                return NotFound();
            }

            _context.DetailSales.Remove(detailSale);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DetailSaleExists(int id)
        {
            return _context.DetailSales.Any(e => e.Id == id);
        }
    }
}
