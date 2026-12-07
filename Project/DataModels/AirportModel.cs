public class AirportModel
{
    public Int64 Id { get; set; }

    public string City { get; set; } = "";

    public string Name { get; set; } = "";

    public AirportModel(Int64 id, string city, string name)
    {
        Id = id;
        City = city;
        Name = name;
    }
}