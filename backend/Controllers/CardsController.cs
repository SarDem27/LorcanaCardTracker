using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Linq;
using LorcanaBackend.Data;
using LorcanaBackend.Models;

namespace LorcanaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllCards()
        {
            return Ok(_context.Cards.ToList());
        }

        [HttpPost]
        public IActionResult AddCard(Card card)
        {
            _context.Cards.Add(card);
            _context.SaveChanges();
            return Ok(card);
        }

        [HttpGet("lorcana")]
        public async Task<IActionResult> GetLorcanaCards()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync("https://api.lorcana-api.com/cards/all?page=1");
            return Ok(response);
        }
    }
}
