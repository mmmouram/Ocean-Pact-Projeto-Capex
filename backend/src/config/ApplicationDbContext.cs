using Microsoft.EntityFrameworkCore;
using backend.src.models;

namespace backend.src.config
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProjetoCapex> ProjetosCapex { get; set; }
        public DbSet<Embarcacao> Embarcacoes { get; set; }
        public DbSet<JanelaOperacao> JanelasOperacao { get; set; }
    }
}