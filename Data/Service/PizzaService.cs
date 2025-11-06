namespace BlazingPizza.Data.Service;

using BlazingPizza.Pages;
using Pizza = BlazingPizza.Pizza;

public class PizzaService
{
    public async Task<Pizza[]> GetPizzasAsync()
    {
        List<Pizza> pizzas = [];

        await Task.Delay(1500);

        pizzas.AddRange(
            [
                new() {Id = 1, Name = "The Baconizator", Description = "This pizza has EVERY kindo of bacon", Price = 15.99m, Vegan = false, Vegetarian = false },
                new() {Id = 1, Name = "Buffalo Chicken", Description = "Not blazing, but a bit on the spicey side", Price = 15.99m, Vegan = false, Vegetarian = false },
                new() {Id = 1, Name = "Veggie Delight", Description = "Your cardiologist would prefer you order this one", Price = 15.99m, Vegan = true, Vegetarian = true },
                new() {Id = 1, Name = "Margherita", Description = "Your on your way to a sunny beach in the Gulf Coast", Price = 15.99m, Vegan = false, Vegetarian = true },
                new() {Id = 1, Name = "The Cheesin Za", Description = "Pizza that'll have you cheesin", Price = 15.99m, Vegan = true, Vegetarian = false },
                new() {Id = 1, Name = "Classic Pepp", Description = "What a classic", Price = 15.99m, Vegan = false, Vegetarian = false },
            ]);

        return [.. pizzas];
    }
}