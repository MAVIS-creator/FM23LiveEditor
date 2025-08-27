namespace FM23LiveEditor.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CA { get; set; }
        public int PA { get; set; }
        public int ClubId { get; set; }
    }
}
