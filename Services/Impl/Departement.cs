using Models;
using Data;

namespace Services
{
    public class DepartementService :IDepartementService
    {
        private readonly GesEmpDbContext _context;
        private readonly ILogger<DepartementService> _logger;
        public DepartementService(GesEmpDbContext context,ILogger<DepartementService> logger)
        {
            _context =context;
            _logger = logger;
        }
        public IEnumerable<Departement> GetAllDepartements()
        {
            try
            {
                return _context.Departements
                 .Where(d =>d.IsActive)
                 .OrderByDescending(d => d.DateCreation)
                 .ToList();
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la recuperation des départements");
                throw;
            }
        }
    }
}