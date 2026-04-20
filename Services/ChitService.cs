using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class ChitService
{
    private readonly ChitDbContext _context;

    public ChitService(ChitDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Chit> GetAll() => _context.Chits.Include(c => c.Terms).ToList();

    public Chit? GetById(Guid id) => _context.Chits.Include(c => c.Terms).FirstOrDefault(c => c.Id == id);

    public Chit Create(Chit chit)
    {
        _context.Chits.Add(chit);
        _context.SaveChanges();
        return chit;
    }

    public ChitTerm AddTerm(Guid chitId, ChitTerm term)
    {
        var chit = GetById(chitId);
        if (chit == null) throw new Exception("Chit not found");
        term.ChitId = chitId;
        _context.ChitTerms.Add(term);
        _context.SaveChanges();
        return term;
    }

    public IEnumerable<ChitTerm> GetTerms(Guid chitId)
    {
        return _context.ChitTerms.Where(t => t.ChitId == chitId).ToList();
    }
}