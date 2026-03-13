namespace TaskSwap.Shared.Models;

public enum TaskCategory
{
    Tech = 1,        // Техника/Интернет
    Education = 2,    // Обучение/Консультации  
    Pet = 3,          // Животные
    Design = 4,       // Дизайн/Креатив
    Translation = 5,  // Переводы
    Other = 6         // Другое
}

public enum TaskStatus
{
    Open = 1,         // Открыта
    InProgress = 2,   // В работе
    Completed = 3,    // Завершена
    Cancelled = 4     // Отменена
}

public enum SessionStatus
{
    Scheduled = 1,
    Active = 2,
    Completed = 3,
    Cancelled = 4
}