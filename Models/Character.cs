namespace Tekken.Models
{
    public class Character
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; }
        
        public string Nationality { get; set; }

        public int DebutYear { get; set; } 

        public string FightingStyle { get; set; }
    }
}
