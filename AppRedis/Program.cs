using System.Text;
using AppRedis.Data;
using AppRedis.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TaskManagerDb>(options => options.UseInMemoryDatabase("TaskManagerDb"));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
    options.InstanceName = "MeuApp_";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();


app.MapGet("/tarefas/", async (TaskManagerDb db) =>
    await db.Tarefa.ToListAsync());

app.MapGet("/tarefas/{id}", async (int id, TaskManagerDb db) =>
    await db.Tarefa.FindAsync() is Tarefa tarefa
        ? Results.Ok(tarefa)
        : Results.NotFound());

app.MapPost("/tarefas", async (List<Tarefa> tarefas, TaskManagerDb db) =>
{
    foreach (var item in tarefas)
    {
        db.Tarefa.Add(item);
    }
    await db.SaveChangesAsync();
    return Results.Created();
});

app.MapPut("/tarefas/{id}", async (int id, Tarefa tarefaAtualizada, TaskManagerDb db) =>
{
    var tarefa = await db.Tarefa.FindAsync(id);
    if (tarefa is null)
        return Results.NotFound();

    tarefa.AtualizarTarefa(tarefaAtualizada.Nome, tarefaAtualizada.Descricao, tarefaAtualizada.Concluido);

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/tarefa/{id}", async (int id, TaskManagerDb db) =>
{
    var tarefa = await db.Tarefa.FindAsync(id);

    if (tarefa is null)
        return Results.NotFound();

    db.Tarefa.Remove(tarefa);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapGet("/tarefa/cache", async (TaskManagerDb db, IDistributedCache cache) =>
{
    var cacheKey = "tarefas";
    string serializeTarefa;
    var tarefa = new List<Tarefa>();
    var consutlaCacheRedis = await cache.GetAsync(cacheKey);

    if (consutlaCacheRedis != null)
    {
        serializeTarefa = Encoding.UTF8.GetString(consutlaCacheRedis);
        tarefa = JsonConvert.DeserializeObject<List<Tarefa>>(serializeTarefa);
        return Results.Ok(tarefa);
    }
    else
    {
        tarefa = await db.Tarefa.ToListAsync();
        serializeTarefa = JsonConvert.SerializeObject(tarefa);
        consutlaCacheRedis = Encoding.UTF8.GetBytes(serializeTarefa);

        var options = new DistributedCacheEntryOptions().SetAbsoluteExpiration(DateTime.Now.AddMinutes(10))
            .SetSlidingExpiration(TimeSpan.FromMinutes(2));

        await cache.SetAsync(cacheKey, consutlaCacheRedis, options);
    }

    return Results.Ok(tarefa);
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}


#region 
//Carga para teste 
// [
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },
//   {
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   },{
//     "nome": "tarefa 01",
//     "descricao": "descricao tarefa 01"
//   },
//   {
//     "nome": "tarefa 02",
//     "descricao": "descricao tarefa 02"
//   }
// ]
#endregion