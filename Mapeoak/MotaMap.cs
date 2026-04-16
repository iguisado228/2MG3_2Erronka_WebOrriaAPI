using FluentNHibernate.Mapping;
using _2MG3_2Erronka_WebOrriaAPI.Modeloak;

namespace _2MG3_2Erronka_WebOrriaAPI.Mapeoak
{
    public class MotaMap : ClassMap<Mota>
    {
        public MotaMap()
        {
            Table("mota");

            Id(x => x.Id).Column("id").GeneratedBy.Assigned();
            Map(x => x.Izena).Column("izena");
        }
    }
}
