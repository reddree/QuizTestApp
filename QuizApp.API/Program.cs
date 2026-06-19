using QuizApp.API.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// 1. Регистрируем CORS-политику
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()   
              .AllowAnyMethod()   
              .AllowAnyHeader();  
    });
});

// 2. Регистрируем сервисы Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Quiz & Quiz App API",
        Version = "v1",
        Description = "API для управления тестами и квизами (Итоговая работа ДПО)"
    });
});

var app = builder.Build();

// 3. Подключаем CORS middleware
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    });
}

// Пути к файлам данных
const string QuizzesFilePath = "quizzes.json";

// Хелперы для работы с файлом
List<Quiz> ReadQuizzesFromFile()
{
    if (!File.Exists(QuizzesFilePath)) return new List<Quiz>();
    var json = File.ReadAllText(QuizzesFilePath);
    return JsonSerializer.Deserialize<List<Quiz>>(json) ?? new List<Quiz>();
}

void WriteQuizzesToFile(List<Quiz> quizzes)
{
    var json = JsonSerializer.Serialize(quizzes, new JsonSerializerOptions { WriteIndented = true });
    // ИСПРАВЛЕНО: Удалена лишняя строка File.ReadAllText, которая вызывала сбои
    File.WriteAllText(QuizzesFilePath, json);
}

// ==================== ЭНДПОИНТЫ API ====================

// 1. GET /api/quizzes — Получить все тесты
app.MapGet("/api/quizzes", () =>
{
    return Results.Ok(ReadQuizzesFromFile());
});

// 2. GET /api/quizzes/{id} — Получить тест по ID
app.MapGet("/api/quizzes/{id:int}", (int id) =>
{
    var quizzes = ReadQuizzesFromFile();
    var quiz = quizzes.FirstOrDefault(q => q.Id == id);
    return quiz is not null ? Results.Ok(quiz) : Results.NotFound(new { message = "Тест не найден" });
});

// 3. POST /api/quizzes — Создать новый тест
app.MapPost("/api/quizzes", (Quiz newQuiz) =>
{
    if (string.IsNullOrWhiteSpace(newQuiz.Title))
    {
        return Results.BadRequest(new { message = "Ошибка валидации: Название теста не может быть пустым" });
    }

    if (newQuiz.Questions == null || newQuiz.Questions.Count == 0)
    {
        return Results.BadRequest(new { message = "Ошибка валидации: В тесте должен быть минимум один вопрос" });
    }

    for (int i = 0; i < newQuiz.Questions.Count; i++)
    {
        var q = newQuiz.Questions[i];

        if (string.IsNullOrWhiteSpace(q.Text))
        {
            return Results.BadRequest(new { message = $"Ошибка валидации: Текст вопроса №{i + 1} не заполнен" });
        }

        if (q.Type == "text")
        {
            if (string.IsNullOrWhiteSpace(q.CorrectAnswer))
            {
                return Results.BadRequest(new { message = $"Ошибка валидации: Для открытого вопроса №{i + 1} не указан правильный ответ" });
            }
        }
        else 
        {
            if (q.CorrectIndices == null || q.CorrectIndices.Count == 0)
            {
                return Results.BadRequest(new { message = $"Ошибка валидации: В вопросе №{i + 1} не выбран правильный вариант ответа" });
            }

            if (q.Options == null || q.Options.Count == 0 || q.Options.Any(o => string.IsNullOrWhiteSpace(o)))
            {
                return Results.BadRequest(new { message = $"Ошибка валидации: В вопросе №{i + 1} присутствуют пустые варианты ответов" });
            }
        }
    }

    var quizzes = ReadQuizzesFromFile();
    newQuiz.Id = quizzes.Count > 0 ? quizzes.Max(q => q.Id) + 1 : 1;

    for (int i = 0; i < newQuiz.Questions.Count; i++)
    {
        newQuiz.Questions[i].Id = i + 1;
    }

    quizzes.Add(newQuiz);
    WriteQuizzesToFile(quizzes);

    return Results.Created($"/api/quizzes/{newQuiz.Id}", newQuiz);
});

// 4. PUT /api/quizzes/{id} — Редактировать тест
app.MapPut("/api/quizzes/{id:int}", (int id, Quiz updatedQuiz) =>
{
    var quizzes = ReadQuizzesFromFile();
    var index = quizzes.FindIndex(q => q.Id == id);
    
    if (index == -1)
    {
        return Results.NotFound(new { message = $"Тест с ID {id} не найден" });
    }

    if (string.IsNullOrWhiteSpace(updatedQuiz.Title))
    {
        return Results.BadRequest(new { message = "Ошибка валидации: Название теста не может быть пустым" });
    }

    if (updatedQuiz.Questions == null || updatedQuiz.Questions.Count == 0)
    {
        return Results.BadRequest(new { message = "Ошибка валидации: В тесте должен быть минимум один вопрос" });
    }

    for (int i = 0; i < updatedQuiz.Questions.Count; i++)
    {
        var q = updatedQuiz.Questions[i];

        if (string.IsNullOrWhiteSpace(q.Text))
        {
            return Results.BadRequest(new { message = $"Ошибка валидации: Текст вопроса №{i + 1} не заполнен" });
        }

        if (q.Type == "text")
        {
            if (string.IsNullOrWhiteSpace(q.CorrectAnswer))
            {
                return Results.BadRequest(new { message = $"Ошибка валидации: Для открытого вопроса №{i + 1} не указан правильный ответ" });
            }
        }
        else 
        {
            if (q.CorrectIndices == null || q.CorrectIndices.Count == 0)
            {
                return Results.BadRequest(new { message = $"Ошибка валидации: В вопросе №{i + 1} не выбран правильный вариант ответа" });
            }

            if (q.Options == null || q.Options.Count == 0 || q.Options.Any(o => string.IsNullOrWhiteSpace(o)))
            {
                return Results.BadRequest(new { message = $"Ошибка валидации: В вопросе №{i + 1} присутствуют пустые варианты ответов" });
            }
        }
    }

    updatedQuiz.Id = id;
    for (int i = 0; i < updatedQuiz.Questions.Count; i++)
    {
        updatedQuiz.Questions[i].Id = i + 1;
    }

    quizzes[index] = updatedQuiz;
    WriteQuizzesToFile(quizzes);

    return Results.Ok(updatedQuiz);
});

// 5. DELETE /api/quizzes/{id} — Удалить тест по ID
app.MapDelete("/api/quizzes/{id:int}", (int id) =>
{
    var quizzes = ReadQuizzesFromFile();
    var quizToRemove = quizzes.FirstOrDefault(q => q.Id == id);
    
    if (quizToRemove is null)
    {
        return Results.NotFound(new { message = $"Тест с ID {id} не найден" });
    }

    quizzes.Remove(quizToRemove);
    WriteQuizzesToFile(quizzes);

    return Results.Ok(new { message = $"Тест с ID {id} успешно удален" });
});

app.Run();