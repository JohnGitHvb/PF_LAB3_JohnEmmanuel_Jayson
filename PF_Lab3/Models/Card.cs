using System.ComponentModel.DataAnnotations;

namespace PF_Lab3.Models
{
    public class Card
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Rarity { get; set; }
        public string CharacterImage { get; set; } // Path or URL to image
        public string? Description { get; set; } // Optional: Card description
        // TODO: Add any other relevant properties for a card
    }
}