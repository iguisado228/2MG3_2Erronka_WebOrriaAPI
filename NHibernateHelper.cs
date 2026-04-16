using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Tool.hbm2ddl;

namespace _2MG3_2Erronka_WebOrriaAPI
{
    public static class NHibernateHelper
    {
        private static ISessionFactory? _sessionFactory;

        public static ISessionFactory SessionFactory =>
            _sessionFactory ?? throw new InvalidOperationException("NHibernate ez da hasieratu.");

        public static void Hasieratu(string konexioKatea)
        {
            _sessionFactory ??= SortuSessionFactory(konexioKatea);
        }

        private static ISessionFactory SortuSessionFactory(string konexioKatea)
        {
            var konfigurazioa = Fluently.Configure()
                .Database(
                    MySQLConfiguration.Standard.ConnectionString(konexioKatea)
                )
                .Mappings(m =>
                {
                    m.FluentMappings.AddFromAssembly(typeof(NHibernateHelper).Assembly);
                })
                .ExposeConfiguration(cfg =>
                {
                    cfg.SetProperty("current_session_context_class", "async_local");
                })
                .BuildConfiguration();

            EguneratuEskemak(konfigurazioa);

            return konfigurazioa.BuildSessionFactory();
        }

        private static void EguneratuEskemak(NHibernate.Cfg.Configuration konfigurazioa)
        {
            var schemaUpdate = new SchemaUpdate(konfigurazioa);
            schemaUpdate.Execute(false, true);
        }
    }
}
