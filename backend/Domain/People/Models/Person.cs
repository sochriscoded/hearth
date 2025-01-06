namespace People;

public class Person
{
    public string Name { get; set; }
    public DateTime Birthday { get; set; }
    public int Age => DateTime.Now.Year - Birthday.Year;
    public string Address { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string Zip { get; set; }
    public string Gender { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public bool IsUser { get; set; }
    public int Id { get; set; }
}
