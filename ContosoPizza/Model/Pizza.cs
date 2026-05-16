namespace ContosoPizza.Models;

public class Pizza
{
    public int Id { get; set; }
    /// <summary>
    /// Piza name.
    /// </summary>
    /// <example>Pepperoni</example>
    public string? Name { get; set; }
    public bool IsGlutenFree { get; set; }
}