namespace People;
public class Family
{
    public const string FamModuleId = "FAM"; 
    public string FamilyName { get; set; }
    public int Id { get; set; }
    public List<Person> Members { get; set; } = new List<Person>();
    public List<(Person, IRelationship)> Relationships { get; set; } = new List<(Person, IRelationship)>();
    public Family(string familyName, string moduleId)
    {
        FamilyName = familyName;
        
    }
    //Create Verification to ensure this actions wants to be taken.
    //Log this action
    void AddMember(Person person)
    {
        Members.Add(person);
    }
    
    //Create Verification to ensure this actions wants to be taken.
    //Log this action
    void removeMember(Person person)
    {
        Members.Remove(person);
    }
    
    //Same As above
    void setMemberRelationship(Person person, IRelationship relationship)
    {
        Relationships.Add((person, relationship));
    }
    //mismo
    void removeMemberRelationship(Person person, IRelationship relationship)
    {
        Relationships.Remove((person, relationship));
    }
    
    
}