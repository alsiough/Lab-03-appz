namespace PlacesApp.DAL.Entities
{
    public class QuestionEntity
    {
        public int Id { get; set; }
        public int PlaceId { get; set; }
        public string Text { get; set; }
    }
}