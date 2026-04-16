using NHibernate;

namespace _2MG3_2Erronka_WebOrriaAPI
{
    public class NHibernateSessionMiddleware
    {
        private readonly RequestDelegate _hurrengoa;
        private readonly ISessionFactory _sessionFactory;

        public NHibernateSessionMiddleware(RequestDelegate hurrengoa, ISessionFactory sessionFactory)
        {
            _hurrengoa = hurrengoa;
            _sessionFactory = sessionFactory;
        }

        public async Task Invoke(HttpContext context)
        {
            var session = _sessionFactory.OpenSession();
            NHibernate.Context.CurrentSessionContext.Bind(session);

            try
            {
                await _hurrengoa(context);

                if (session.IsOpen)
                {
                    await session.FlushAsync();
                }
            }
            finally
            {
                NHibernate.Context.CurrentSessionContext.Unbind(_sessionFactory);

                if (session.IsOpen)
                {
                    session.Dispose();
                }
            }
        }
    }
}
