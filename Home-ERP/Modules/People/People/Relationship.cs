namespace People;

public class Relationship
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public int RelatedPersonId { get; set; }
    public string RelationshipType { get; set; }
}