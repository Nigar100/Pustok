using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvc.Data;
using PustokMvc.Models;

namespace PustokMvc.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
 public class ProductsController : ControllerBase
 {
 private readonly AppDbContext _db;
 public ProductsController(AppDbContext db)
 {
 _db = db;
 }

 [HttpGet]
 public async Task<IActionResult> Get()
 {
 var products = await _db.Products.ToListAsync();
 return Ok(products);
 }

 [HttpGet("{id}")]
 public async Task<IActionResult> Get(int id)
 {
 var product = await _db.Products.FindAsync(id);
 if (product == null) return NotFound();
 return Ok(product);
 }

 [HttpPost]
 public async Task<IActionResult> Create([FromBody] Product product)
 {
 _db.Products.Add(product);
 await _db.SaveChangesAsync();
 return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
 }

 [HttpPut("{id}")]
 public async Task<IActionResult> Update(int id, [FromBody] Product product)
 {
 var exist = await _db.Products.FindAsync(id);
 if (exist == null) return NotFound();
 exist.Name = product.Name;
 exist.Description = product.Description;
 exist.Price = product.Price;
 await _db.SaveChangesAsync();
 return NoContent();
 }

 [HttpDelete("{id}")]
 public async Task<IActionResult> Delete(int id)
 {
 var exist = await _db.Products.FindAsync(id);
 if (exist == null) return NotFound();
 _db.Products.Remove(exist);
 await _db.SaveChangesAsync();
 return NoContent();
 }
 }
}