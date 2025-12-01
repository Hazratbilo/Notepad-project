using Microsoft.EntityFrameworkCore;
using Notepad.Models;

namespace Notepad.Context
{
  
    public class NoteContext : DbContext
    {
      
        public NoteContext(DbContextOptions<NoteContext> options) : base(options)
        {

        }

        public DbSet<Note> Notes { get; set; }
    }
}
