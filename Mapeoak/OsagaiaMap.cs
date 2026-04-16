using FluentNHibernate.Mapping;
using _2MG3_2Erronka_WebOrriaAPI.Modeloak;

namespace _2MG3_2Erronka_WebOrriaAPI.Mapeoak
{
    public class OsagaiaMap : ClassMap<Osagaia>
    {
        public OsagaiaMap()
        {
            Table("osagaiak");

            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Izena).Column("izena");
            Map(x => x.Prezioa).Column("prezioa");
            Map(x => x.Stock).Column("stock");
            Map(x => x.HornitzaileakId).Column("hornitzaileak_id");
        }
    }
}
