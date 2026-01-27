public class Card {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Ink { get; set; }
    public string Type { get; set; }
    public bool Owned { get; set; } // track if user owns the card
}
