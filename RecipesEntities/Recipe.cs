using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace RecipesEntities;
public class Recipe
{
    public int Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; } = "";
    public string Instructions { get; set; } = "";
    public int PrepTimeMinutes { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Ingredient> Ingredients { get; set; } = new();
    public string? Notes { get; set; }
}