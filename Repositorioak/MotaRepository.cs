using _2MG3_2Erronka_WebOrriaAPI.Modeloak;

namespace _2MG3_2Erronka_WebOrriaAPI.Repositorioak
{
    public class MotaRepository
    {
        private readonly NHibernate.ISession _session;

        public MotaRepository(NHibernate.ISessionFactory sessionFactory)
        {
            _session = sessionFactory.GetCurrentSession();
        }

        public virtual IList<Mota> GetAll()
        {
            return _session.Query<Mota>()
                .OrderBy(x => x.Id)
                .ToList();
        }

        public virtual Mota? Get(int id)
        {
            return _session.Query<Mota>().FirstOrDefault(x => x.Id == id);
        }
    }
}
