using AppRedis.Model;
using Microsoft.EntityFrameworkCore;

namespace AppRedis.Data;

public class TaskManagerDb(DbContextOptions<TaskManagerDb> options): DbContext(options)
{
    public DbSet<Tarefa> Tarefa { get; set; }
}