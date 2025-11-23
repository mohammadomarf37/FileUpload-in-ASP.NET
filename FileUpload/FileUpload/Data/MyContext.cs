using FileUpload.Models;
using Microsoft.EntityFrameworkCore;

namespace FileUpload.Data
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options) { }
        public DbSet<Files> tbl_files { get; set; }
    }
}
