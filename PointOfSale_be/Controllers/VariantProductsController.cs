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
    public class VariantProductsController : ControllerBase
    {
        private readonly Context _context;

        public VariantProductsController(Context context)
        {
            _context = context;
        }

        // GET: api/VariantProducts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VariantProduct>>> GetVariantProducts()
        {
            return await _context.VariantProducts.ToListAsync();
        }

        // GET: api/VariantProducts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VariantProduct>> GetVariantProduct(int id)
        {
            var variantProduct = await _context.VariantProducts.FindAsync(id);

            if (variantProduct == null)
            {
                return NotFound();
            }

            return variantProduct;
        }

        // PUT: api/VariantProducts/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVariantProduct(int id, VariantProduct variantProduct)
        {
            if (id != variantProduct.Id)
            {
                return BadRequest();
            }

            _context.Entry(variantProduct).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VariantProductExists(id))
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

        // POST: api/VariantProducts
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<VariantProduct>> PostVariantProduct(VariantProduct variantProduct)
        {
            _context.VariantProducts.Add(variantProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetVariantProduct", new { id = variantProduct.Id }, variantProduct);
        }

        // DELETE: api/VariantProducts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVariantProduct(int id)
        {
            var variantProduct = await _context.VariantProducts.FindAsync(id);
            if (variantProduct == null)
            {
                return NotFound();
            }

            _context.VariantProducts.Remove(variantProduct);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool VariantProductExists(int id)
        {
            return _context.VariantProducts.Any(e => e.Id == id);
        }
    }
}
