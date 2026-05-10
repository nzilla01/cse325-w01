using Microsoft.AspNetCore.Mvc;
using PizzaApi.Models;
using PizzaApi.Services;

namespace PizzaApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    // GET /pizza  →  200 OK
    [HttpGet]
    public ActionResult<List<Pizza>> GetAll() =>
        Ok(PizzaService.GetAll());

    // GET /pizza/{id}  →  200 OK  or  404 Not Found
    [HttpGet("{id}")]
    public ActionResult<Pizza> Get(int id)
    {
        var pizza = PizzaService.Get(id);
        if (pizza is null)
            return NotFound();
        return Ok(pizza);
    }

    // POST /pizza  →  201 Created
    [HttpPost]
    public IActionResult Create(Pizza pizza)
    {
        PizzaService.Add(pizza);
        return CreatedAtAction(nameof(Get), new { id = pizza.Id }, pizza);
    }

    // PUT /pizza/{id}  →  204 No Content  or  400 Bad Request
    [HttpPut("{id}")]
    public IActionResult Update(int id, Pizza pizza)
    {
        if (id != pizza.Id)
            return BadRequest();

        var existing = PizzaService.Get(id);
        if (existing is null)
            return NotFound();

        PizzaService.Update(pizza);
        return NoContent();
    }

    // DELETE /pizza/{id}  →  204 No Content  or  404 Not Found
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var pizza = PizzaService.Get(id);
        if (pizza is null)
            return NotFound();

        PizzaService.Delete(id);
        return NoContent();
    }
}
