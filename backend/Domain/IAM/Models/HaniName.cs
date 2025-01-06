namespace IAM;

public interface HaniName
{
    public int HaniId { get; set; }
    public int HaniPublicLevelOfAccessId { get; set; }
    public string HaniServiceAccessID { get; set; }
    public List<(int, string)> ServiceList { get; set; }
    public string UserId { get; set; }
    public string HaniCompleteId { get; set; }
}

//Getters and setters methods