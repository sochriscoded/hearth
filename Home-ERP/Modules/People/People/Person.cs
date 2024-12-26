namespace People;

public class Person
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string ContactInfo { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }
    public string Phone { get; set; }

    // Complex Aspects
    public EducationInfo Education { get; set; }
    public HealthInfo Health { get; set; }
    public List<Relationship> Relationships { get; set; }
    public FinancialProfile Financial { get; set; }
    public List<Milestones> Milestones { get; set; }
}