namespace lab28v11;
 
public class Car
{
    public int Id { get; set; }
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public decimal Price { get; set; }
    public Manufacturer Manufacturer { get; set; } = new();
 
    public override string ToString()
    {
        return $"[{Id}] {Manufacturer.Name} {Model} | {Year} р. | ${Price:N0}";
    }
}
 