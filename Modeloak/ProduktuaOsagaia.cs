namespace _2MG3_2Erronka_WebOrriaAPI.Modeloak
{
    public class ProduktuaOsagaia
    {
        public virtual Produktua Produktua { get; set; } = null!;
        public virtual Osagaia Osagaia { get; set; } = null!;
        public virtual int Kantitatea { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not ProduktuaOsagaia bestea)
            {
                return false;
            }

            return Produktua.Id == bestea.Produktua.Id && Osagaia.Id == bestea.Osagaia.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Produktua.Id, Osagaia.Id);
        }
    }
}
