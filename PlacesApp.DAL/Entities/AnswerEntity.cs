namespace PlacesApp.DAL.Entities
{
    public class AnswerEntity
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; }
}
}