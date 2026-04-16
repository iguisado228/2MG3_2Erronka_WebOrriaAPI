using _2MG3_2Erronka_WebOrriaAPI.Modeloak;
using NHibernate.Linq;

namespace _2MG3_2Erronka_WebOrriaAPI.Repositorioak
{
    public class ProduktuaRepository
    {
        private readonly NHibernate.ISession _session;

        public ProduktuaRepository(NHibernate.ISessionFactory sessionFactory)
        {
            _session = sessionFactory.GetCurrentSession();
        }

        public virtual IList<Produktua> GetAll()
        {
            // Eager-load osagaiak (produktuak_has_osagaiak -> osagaiak) osagai-zerrenda JSONean beti egon dadin.
            var zerrenda = _session.Query<Produktua>()
                .Where(p => p.Stock > 0)
                .FetchMany(p => p.Osagaiak)
                .ThenFetch(po => po.Osagaia)
                .ToList();

            return zerrenda
                .GroupBy(p => p.Id)
                .Select(g => g.First())
                .Where(p => p.Stock > 0)
                .OrderBy(p => p.MotaId)
                .ThenBy(p => p.Izena)
                .ToList();
        }

        public virtual Produktua? Get(int id)
        {
            var produktua = _session.Query<Produktua>()
                .Where(x => x.Stock > 0)
                .FetchMany(p => p.Osagaiak)
                .ThenFetch(po => po.Osagaia)
                .FirstOrDefault(x => x.Id == id);

            return produktua is { Stock: > 0 } ? produktua : null;
        }
    }
}
