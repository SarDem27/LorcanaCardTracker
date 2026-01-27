using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class CardsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CardsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET api/cards -> local database
    [HttpGet]
    public IActionResult GetAllCards()
    {
        return Ok(_context.Cards.ToList());
    }

    // POST api/cards -> add to local database
    [HttpPost]
    public IActionResult AddCard(Card card)
    {
        _context.Cards.Add(card);
        _context.SaveChanges();
        return Ok(card);
    }

    // GET api/cards/lorcana -> fetch from Lorcana API
    [HttpGet("lorcana")]
    public async Task<IActionResult> GetLorcanaCards()
    {
        using var client = new HttpClient();
        var response = await client.GetStringAsync("https://api.lorcana-api.com/cards/all?page=1");
        return Ok(response);
    }
}
