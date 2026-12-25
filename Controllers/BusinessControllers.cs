using ClosedXML.Excel;
using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize]
public class ExamsController : Controller
{
    private readonly ApplicationDbContext _db;
    public ExamsController(ApplicationDbContext db) { _db=db; }

    public async Task<IActionResult> Index(string? search, string? status)
    {
        var query=_db.Exams.AsNoTracking().Include(x=>x.Language).Include(x=>x.LanguageLevel).Include(x=>x.Sessions).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)){search=search.Trim();query=query.Where(x=>x.Code.Contains(search)||x.Name.Contains(search));}
        if(!string.IsNullOrWhiteSpace(status)){query=query.Where(x=>x.Status==status);}
        ViewBag.Search=search;ViewBag.Status=status;
        ViewBag.Locations=await _db.ExamLocations.AsNoTracking().OrderBy(x=>x.Name).ToListAsync();
        return View(await query.OrderBy(x=>x.Code).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var exam=await _db.Exams.AsNoTracking().Include(x=>x.Language).Include(x=>x.LanguageLevel)
            .Include(x=>x.Sessions).ThenInclude(x=>x.ExamLocation).FirstOrDefaultAsync(x=>x.Id==id);
        return exam==null?NotFound():View(exam);
    }

    [Authorize(Roles="Administrator,Manager,ExamStaff")]
    public async Task<IActionResult> Export()
    {
        var rows=await _db.Exams.AsNoTracking().Include(x=>x.Language).Include(x=>x.LanguageLevel).Include(x=>x.Sessions).ToListAsync();
        using var wb=new XLWorkbook();var ws=wb.AddWorksheet("Ky thi");
        ws.Cell(1,1).Value="MA KY THI";ws.Cell(1,2).Value="TEN KY THI";ws.Cell(1,3).Value="NGOAI NGU";ws.Cell(1,4).Value="TRINH DO";ws.Cell(1,5).Value="SO DOT THI";ws.Cell(1,6).Value="TRANG THAI";
        for(var i=0;i<rows.Count;i++){var r=rows[i];var c=i+2;ws.Cell(c,1).Value=r.Code;ws.Cell(c,2).Value=r.Name;ws.Cell(c,3).Value=r.Language?.Name;ws.Cell(c,4).Value=r.LanguageLevel?.Name;ws.Cell(c,5).Value=r.Sessions.Count;ws.Cell(c,6).Value=r.Status;}
        ws.RangeUsed()!.Style.Alignment.WrapText=true;ws.Columns().AdjustToContents();
        using var stream=new MemoryStream();wb.SaveAs(stream);
        return File(stream.ToArray(),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","DanhSachKyThi_DEMO.xlsx");
    }
}

[Authorize]
public class RegistrationsController : Controller
{
    private readonly ApplicationDbContext _db;
    public RegistrationsController(ApplicationDbContext db){_db=db;}
    public async Task<IActionResult> Index(string? search,string? status)
    {
        var q=_db.ExamRegistrations.AsNoTracking().Include(x=>x.Candidate).Include(x=>x.Exam).Include(x=>x.ExamSession).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)){search=search.Trim();q=q.Where(x=>x.Code.Contains(search)||x.RegistrationNumber.Contains(search)||x.Candidate!.FullName.Contains(search));}
        if(!string.IsNullOrWhiteSpace(status))q=q.Where(x=>x.Status==status);
        ViewBag.Search=search;ViewBag.Status=status;
        return View(await q.OrderBy(x=>x.Code).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var r=await _db.ExamRegistrations.AsNoTracking().Include(x=>x.Candidate).Include(x=>x.Exam).ThenInclude(x=>x!.Language)
            .Include(x=>x.Exam).ThenInclude(x=>x!.LanguageLevel).Include(x=>x.ExamSession).FirstOrDefaultAsync(x=>x.Id==id);
        return r==null?NotFound():View(r);
    }
}

[Authorize]
public class ResultsController : Controller
{
    private readonly ApplicationDbContext _db;
    public ResultsController(ApplicationDbContext db){_db=db;}
    public async Task<IActionResult> Index(string? search,string? status)
    {
        var q=_db.ExamResults.AsNoTracking().Include(x=>x.ExamRegistration).ThenInclude(x=>x!.Candidate).Include(x=>x.ExamRegistration).ThenInclude(x=>x!.ExamSession).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)){search=search.Trim();q=q.Where(x=>x.Code.Contains(search)||x.ExamRegistration!.Code.Contains(search)||x.ExamRegistration.Candidate!.FullName.Contains(search));}
        if(!string.IsNullOrWhiteSpace(status))q=q.Where(x=>x.Status==status);
        ViewBag.Search=search;ViewBag.Status=status;
        return View(await q.OrderBy(x=>x.Code).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var r=await _db.ExamResults.AsNoTracking().Include(x=>x.ExamRegistration).ThenInclude(x=>x!.Candidate).Include(x=>x.ExamRegistration).ThenInclude(x=>x!.ExamSession).Include(x=>x.Histories).FirstOrDefaultAsync(x=>x.Id==id);
        return r==null?NotFound():View(r);
    }
}

[Authorize]
public class AppealsController : Controller
{
    private readonly ApplicationDbContext _db;
    public AppealsController(ApplicationDbContext db){_db=db;}
    public async Task<IActionResult> Index(string? search,string? status)
    {
        var q=_db.AppealRequests.AsNoTracking().Include(x=>x.ExamResult).ThenInclude(x=>x!.ExamRegistration).ThenInclude(x=>x!.Candidate).Include(x=>x.Histories).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)){search=search.Trim();q=q.Where(x=>x.Code.Contains(search)||x.RequestedSkills.Contains(search)||x.ExamResult!.ExamRegistration!.Candidate!.FullName.Contains(search));}
        if(!string.IsNullOrWhiteSpace(status))q=q.Where(x=>x.Status==status);
        ViewBag.Search=search;ViewBag.Status=status;
        return View(await q.OrderBy(x=>x.Code).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var r=await _db.AppealRequests.AsNoTracking().Include(x=>x.ExamResult).ThenInclude(x=>x!.ExamRegistration).ThenInclude(x=>x!.Candidate).Include(x=>x.Histories).FirstOrDefaultAsync(x=>x.Id==id);
        return r==null?NotFound():View(r);
    }
}

[Authorize]
public class CertificatesController : Controller
{
    private readonly ApplicationDbContext _db;
    public CertificatesController(ApplicationDbContext db){_db=db;}
    public async Task<IActionResult> Index(string? search,string? status)
    {
        var q=_db.CertificateIssues.AsNoTracking().Include(x=>x.ExamResult).ThenInclude(x=>x!.ExamRegistration).ThenInclude(x=>x!.Candidate).Include(x=>x.AchievementLevel).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)){search=search.Trim();q=q.Where(x=>x.Code.Contains(search)||x.ExamResult!.ExamRegistration!.Candidate!.FullName.Contains(search));}
        if(!string.IsNullOrWhiteSpace(status))q=q.Where(x=>x.Status==status);
        ViewBag.Search=search;ViewBag.Status=status;
        return View(await q.OrderBy(x=>x.Code).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var r=await _db.CertificateIssues.AsNoTracking().Include(x=>x.ExamResult).ThenInclude(x=>x!.ExamRegistration).ThenInclude(x=>x!.Candidate).Include(x=>x.AchievementLevel).FirstOrDefaultAsync(x=>x.Id==id);
        return r==null?NotFound():View(r);
    }
}
