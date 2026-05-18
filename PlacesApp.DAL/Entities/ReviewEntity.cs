namespace PlacesApp.DAL.Entities
{
    public class ReviewEntity
    {
        public int Id { get; set; }
        public int PlaceId { get; set; }
        public int UserId { get; set; }
        public string Text { get; set; }
        public string MediaFilePath { get; set; }
    }
}