namespace DemoApi.Domain;

/// <summary>Сводка по задачам проекта</summary>
/// <param name="ProjectId">Идентификатор проекта</param>
/// <param name="Total">Общее количество задач проекта</param>
/// <param name="Todo">Количество задач, которые ещё не начаты</param>
/// <param name="InProgress">Количество задач в работе</param>
/// <param name="Done">Количество завершённых задач</param>
/// <param name="Overdue">Незавершённые задачи со сроком раньше сегодняшнего дня</param>
public sealed record ProjectStats(int ProjectId, int Total, int Todo, int InProgress, int Done, int Overdue);
