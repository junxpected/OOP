namespace lab28v11;

public class Manufacturer
{
    public string Name {get; set; } = "";
    public string Country {get; set; } = "";
    public int Founded {get; set; }


    public override string ToString()
    {
        return $"{Name} ({Country}, засн. {Founded})";
    }

}