using FluentNHibernate.Mapping;
using _2MG3_2Erronka_WebOrriaAPI.Modeloak;

namespace _2MG3_2Erronka_WebOrriaAPI.Mapeoak
{
    public class ProduktuaOsagaiaMap : ClassMap<ProduktuaOsagaia>
    {
        public ProduktuaOsagaiaMap()
        {
            Table("produktuak_has_osagaiak");

            CompositeId()
                .KeyReference(x => x.Produktua, "produktuak_id")
                .KeyReference(x => x.Osagaia, "osagaiak_id");

            Map(x => x.Kantitatea).Column("kantitatea").Not.Nullable();
        }
    }
}
