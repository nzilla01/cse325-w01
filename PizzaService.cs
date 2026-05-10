using PizzaApi.Models;

namespace PizzaApi.Services;

public static class PizzaService
{
    static List<Pizza> Pizzas { get; } = new List<Pizza>
    {
        new Pizza { Id = 1, Name = "Classic Italian",    IsGlutenFree = false },
        new Pizza { Id = 2, Name = "Veggie",             IsGlutenFree = true  },
        new Pizza { Id = 3, Name = "Pepperoni",          IsGlutenFree = false },
        // ── Extra record added for assignment Part 2 ──
        new Pizza { Id = 4, Name = "BBQ Chicken",        IsGlutenFree = false },
    };

    public static List<Pizza> GetAll() => Pizzas;

    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

    public static void Add(Pizza pizza)
    {
        pizza.Id = Pizzas.Count > 0 ? Pizzas.Max(p => p.Id) + 1 : 1;
        Pizzas.Add(pizza);
    }

    public static void Update(Pizza pizza)
    {
        var index = Pizzas.FindIndex(p => p.Id == pizza.Id);
        if (index == -1) return;
        Pizzas[index] = pizza;
    }

    public static void Delete(int id)
    {
        var pizza = Get(id);
        if (pizza is null) return;
        Pizzas.Remove(pizza);
    }
}
