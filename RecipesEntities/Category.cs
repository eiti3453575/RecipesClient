using System;
using System.Collections.Generic;
using System.Text;

namespace RecipesEntities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<Recipe> Recipes { get; set; } = new();
}