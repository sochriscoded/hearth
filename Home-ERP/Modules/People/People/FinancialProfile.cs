namespace People;

public class FinancialProfile
{
    public decimal PersonalExpenses { get; set; }
    public decimal SavingsGoal { get; set; }
    public List<Expense> SharedExpenses { get; set; }
}

public class Expense
{
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}