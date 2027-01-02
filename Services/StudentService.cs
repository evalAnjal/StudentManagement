using Microsoft.EntityFrameworkCore;
using studentManagement.Data;
using studentManagement.Models;

namespace studentManagement.Services;

public class SubjectService
{
    private readonly AppDbContext _db;
    public SubjectService(AppDbContext db) => _db = db;

    public Task<List<Subject>> GetSubjectsAsync()
        => _db.Subjects.Include(s => s.Assessments).AsNoTracking().ToListAsync();

    public async Task SaveSubjectAsync(Subject subject)
    {
        if (subject.Id == 0) _db.Subjects.Add(subject);
        else _db.Subjects.Update(subject);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteSubjectAsync(int id)
    {
        var s = await _db.Subjects.FindAsync(id);
        if (s == null) return;
        _db.Subjects.Remove(s);
        await _db.SaveChangesAsync();
    }

    public async Task<(bool Ok, string Message)> AddAssessmentAsync(Assessment a)
    {
        var currentTotal = await _db.Assessments
            .Where(x => x.SubjectId == a.SubjectId)
            .SumAsync(x => x.WeightPercentage);

        if (currentTotal + a.WeightPercentage > 100)
            return (false, $"Total weight would be {currentTotal + a.WeightPercentage}%. Max is 100%.");

        _db.Assessments.Add(a);
        await _db.SaveChangesAsync();
        return (true, "Assessment added.");
    }

    public async Task DeleteAssessmentAsync(int id)
    {
        var a = await _db.Assessments.FindAsync(id);
        if (a == null) return;
        _db.Assessments.Remove(a);
        await _db.SaveChangesAsync();
    }
}