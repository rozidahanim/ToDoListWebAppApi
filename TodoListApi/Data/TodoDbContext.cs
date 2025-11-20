using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TodoListApi.Models;

namespace TodoListApi.Data
{
    public class TodoDBContext : DbContext
    {
        public DbSet<TodoItem> todoItems { get; set; }
        public TodoDBContext(DbContextOptions<TodoDBContext> options) : base(options) { }

    }
}
