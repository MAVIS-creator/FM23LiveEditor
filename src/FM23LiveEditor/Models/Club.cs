namespace FM23LiveEditor.Models
{
    public class Club
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public long Balance { get; set; }
        public long TransferBudget { get; set; }
        public long WageBudget { get; set; }
    }
}
