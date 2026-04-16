using Microsoft.AspNetCore.Mvc;
using _2MG3_2Erronka_WebOrriaAPI.DTOak;
using _2MG3_2Erronka_WebOrriaAPI.Repositorioak;

namespace _2MG3_2Erronka_WebOrriaAPI.Controllers
{
    [ApiController]
    [Route("api/karta")]
    public class KartaController : ControllerBase
    {
        private readonly ProduktuaRepository _produktuaRepository;
        private readonly MotaRepository _motaRepository;

        public KartaController(ProduktuaRepository produktuaRepository, MotaRepository motaRepository)
        {
            _produktuaRepository = produktuaRepository;
            _motaRepository = motaRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var kategoriak = _motaRepository.GetAll()
                .ToDictionary(m => m.Id, m => m.Izena);

            var produktuak = _produktuaRepository.GetAll()
                .Select(p => BihurtuDto(p, kategoriak))
                .ToList();

            return Ok(produktuak);
        }

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var produktua = _produktuaRepository.Get(id);
            if (produktua == null)
            {
                return NotFound();
            }

            var kategoriak = _motaRepository.GetAll()
                .ToDictionary(m => m.Id, m => m.Izena);

            return Ok(BihurtuDto(produktua, kategoriak));
        }

        private static KartakoProduktuaDto BihurtuDto(
            Modeloak.Produktua produktua,
            IReadOnlyDictionary<int, string> kategoriak
        )
        {
            return new KartakoProduktuaDto
            {
                Id = produktua.Id,
                Izena = produktua.Izena,
                Prezioa = produktua.Prezioa,
                Stock = produktua.Stock,
                MotaId = produktua.MotaId,
                Kategoria = kategoriak.TryGetValue(produktua.MotaId, out var kategoria)
                    ? kategoria
                    : "Ezezaguna",
                Osagaiak = produktua.Osagaiak
                    .Select(po => po.Osagaia.Izena)
                    .Distinct()
                    .OrderBy(izena => izena)
                    .ToList()
            };
        }
    }
}
