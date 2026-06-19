namespace QuizApp.API.Models;

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    
    // Тип вопроса: "single", "multiple", "text"
    public string Type { get; set; } = "single"; 
    
    // ДОБАВИЛИ: Уровень сложности ("лёгкий", "средний", "сложный")
    public string Difficulty { get; set; } = "средний";
    
    // Для одиночного/множественного выбора
    public List<string> Options { get; set; } = new();
    
    // Индекс для одиночного, список индексов для множественного
    public List<int> CorrectIndices { get; set; } = new();
    
    // Для открытого вопроса
    public string CorrectAnswer { get; set; } = string.Empty;
}