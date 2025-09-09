using System.Text.Json.Serialization;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

var app = builder.Build();

var sampleTodos = new List<Todo> {
    new(1, "Walk the dog"),
    new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
    new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
    new(4, "Clean the bathroom"),
    new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
};

var todosApi = app.MapGroup("/todos");
todosApi.MapGet("/", () => sampleTodos);
todosApi.MapGet("/{id}", (int id) =>
    sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
        ? Results.Ok(todo)
        : Results.NotFound());

        // 🆕 CREATE
todosApi.MapPost("/", (Todo newTodo) =>
{
    var nextId = sampleTodos.Any() ? sampleTodos.Max(t => t.Id) + 1 : 1;
    var todoWithId = newTodo with { Id = nextId };
    sampleTodos.Add(todoWithId);
    return Results.Created($"/todos/{todoWithId.Id}", todoWithId);
});

// ✏️ UPDATE
todosApi.MapPut("/{id}", (int id, Todo updatedTodo) =>
{
    var index = sampleTodos.FindIndex(t => t.Id == id);
    if (index == -1) return Results.NotFound();

    sampleTodos[index] = updatedTodo with { Id = id };
    return Results.Ok(sampleTodos[index]);
});

// 🗑️ DELETE
todosApi.MapDelete("/{id}", (int id) =>
{
    var todo = sampleTodos.FirstOrDefault(t => t.Id == id);
    if (todo is null) return Results.NotFound();

    sampleTodos.Remove(todo);
    return Results.NoContent();
});

app.Run();

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

[JsonSerializable(typeof(List<Todo>))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
