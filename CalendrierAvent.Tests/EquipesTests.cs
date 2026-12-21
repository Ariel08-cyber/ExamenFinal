using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendrierAvent.Tests
{
    public class EquipesTests
    {
        /// <summary>
        /// Crée un contexte de base de données SQLite en mémoire pour les tests.
        /// Créez ensuite vos fournisseurs de données avec ce contexte.
        /// </summary>
        /// <returns>Le contexte de base de données en mémoire</returns>
        private CalendrierAventDbContext CreerContexte()
        {
            DbContextOptions<CalendrierAventDbContext> options = new DbContextOptionsBuilder<CalendrierAventDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            CalendrierAventDbContext context = new CalendrierAventDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return context;
        }
        private EquipeDataProvider CreerDataProvider(CalendrierAventDbContext context)
        {
            return new EquipeDataProvider(context);
        }

        [Fact]
        public void SupprimerEquipe_ParticipantReste()
        {
            CalendrierAventDbContext context = CreerContexte();
            EquipeDataProvider data = CreerDataProvider(CreerContexte());
            Participant participant = new Participant { Prenom = "Jane", Nom = "Juliet" };
            Equipe equipe = new Equipe { Nom = "Equipe test", Participants = [participant] };

            data.SupprimerEquipe(equipe.Id);
            context.SaveChanges();

            Assert.Null(context.Equipes.Find(equipe));
            Assert.NotNull(context.Participants.Find(participant));

            context.Database.CloseConnection();
            context.Dispose();
        }
    }
}
