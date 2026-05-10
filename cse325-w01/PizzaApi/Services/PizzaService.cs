using PizzaApi.Models;

namespace PizzaApi.Services;

public static class PizzaService
{
    static List<Pizza> Pizzas { get; }
    static int nextId = 1;

    static PizzaService()
    {
        Pizzas = new List<Pizza>
        {
            new Pizza { Id = nextId++, Name = "Classic Italian",     IsGlutenFree = false },
            new Pizza { Id = nextId++, Name = "Veggie",              IsGlutenFree = true  },
            // ── Additional record added for W01 assignment (step 7) ──
            new Pizza { Id = nextId++, Name = "BBQ Chicken Ranch",   IsGlutenFree = false },
        };
    }

    public static List<Pizza> GetAll() => Pizzas;

    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

    public static void Add(Pizza pizza)
    {
        pizza.Id = nextId++;
        Pizzas.Add(pizza);
    }

    public static void Delete(int id)
    {
        var pizza = Get(id);
        if (pizza is not null)
            Pizzas.Remove(pizza);
    }

    public static void Update(Pizza pizza)
    {
        var index = Pizzas.FindIndex(p => p.Id == pizza.Id);
        if (index == -1)
            return;
        Pizzas[index] = pizza;
    }
}
