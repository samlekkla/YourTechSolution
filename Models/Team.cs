using MongoDB.Bson;

namespace YourTechSolution.Models
{
    public class Team
    {
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
    }
}
