using Microsoft.EntityFrameworkCore;

namespace NoteApp.Models
{
    public class NoteDbContext: DbContext
    {
        public NoteDbContext(DbContextOptions<NoteDbContext> options) : base(options)
        {
        }
        public DbSet<Notes> Notes { get; set; }
    }
}
