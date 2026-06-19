// Модель теста
namespace QuizApp.API.Models;

public class Quiz
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Question> Questions { get; set; } = new();
    
    // Новые поля для настройки ограничения времени выполнения теста
    public int DurationHours { get; set; }
    public int DurationMinutes { get; set; }
}