namespace People;

public interface IRelationship
{
    string Description { get; set; }
    int Id { get; set; }
    int PersonId { get; set; }
}