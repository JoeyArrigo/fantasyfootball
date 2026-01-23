using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FantasyFootball.Web.Services;

public class DraftService
{
    private readonly AppDbContext _db;

    public DraftService(AppDbContext db)
    {
        _db = db;
    }

    // To be implemented with TDD in Phase 2
}
