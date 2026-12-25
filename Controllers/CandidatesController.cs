using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;

namespace DemoMVC.Controllers;

[Authorize]
public class CandidatesController : Controller
{
    private readonly ApplicationDbContext _db;

    public CandidatesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [Authorize(Roles = "Administrator,Manager,ExamStaff,Viewer")]
    public async Task<IActionResult> Index(string? search, bool? active, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Candidates.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x =>
                x.CandidateCode.Contains(search) ||
                x.FullName.Contains(search) ||
                (x.IdentityNumber != null && x.IdentityNumber.Contains(search)) ||
                (x.PhoneNumber != null && x.PhoneNumber.Contains(search)));
        }

        if (active.HasValue)
        {
            query = query.Where(x => x.IsActive == active.Value);
        }

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Active = active;
        ViewBag.Page = page;
        ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        ViewBag.Total = total;
        return View(items);
    }

    [Authorize(Roles = "Administrator,Manager,ExamStaff,Viewer")]
    public async Task<IActionResult> Details(int id)
    {
        var candidate = await _db.Candidates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return candidate is null ? NotFound() : View(candidate);
    }

    [Authorize(Roles = "Administrator,Manager,ExamStaff")]
    public IActionResult Create() => View(new Candidate());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Manager,ExamStaff")]
    public async Task<IActionResult> Create(Candidate model)
    {
        if (await _db.Candidates.AnyAsync(x => x.CandidateCode == model.CandidateCode))
        {
            ModelState.AddModelError(nameof(model.CandidateCode), "Ma thi sinh da ton tai.");
        }

        if (!string.IsNullOrWhiteSpace(model.IdentityNumber)
            && await _db.Candidates.AnyAsync(x => x.IdentityNumber == model.IdentityNumber))
        {
            ModelState.AddModelError(nameof(model.IdentityNumber), "CCCD/CMND da co trong ho so khac.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.CandidateCode = model.CandidateCode.Trim();
        model.FullName = model.FullName.Trim();
        model.CreatedAt = DateTime.UtcNow;
        model.CreatedById = User.Identity?.Name;

        _db.Candidates.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Da them ho so thi sinh.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator,Manager,ExamStaff")]
    public async Task<IActionResult> Edit(int id)
    {
        var candidate = await _db.Candidates.FindAsync(id);
        return candidate is null ? NotFound() : View(candidate);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Manager,ExamStaff")]
    public async Task<IActionResult> Edit(int id, Candidate model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (await _db.Candidates.AnyAsync(x =>
            x.Id != id && x.CandidateCode == model.CandidateCode))
        {
            ModelState.AddModelError(nameof(model.CandidateCode), "Ma thi sinh da ton tai.");
        }

        if (!string.IsNullOrWhiteSpace(model.IdentityNumber)
            && await _db.Candidates.AnyAsync(x =>
                x.Id != id && x.IdentityNumber == model.IdentityNumber))
        {
            ModelState.AddModelError(nameof(model.IdentityNumber), "CCCD/CMND da co trong ho so khac.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var candidate = await _db.Candidates.FindAsync(id);
        if (candidate is null)
        {
            return NotFound();
        }

        candidate.CandidateCode = model.CandidateCode.Trim();
        candidate.FullName = model.FullName.Trim();
        candidate.DateOfBirth = model.DateOfBirth;
        candidate.Gender = model.Gender;
        candidate.IdentityNumber = model.IdentityNumber;
        candidate.Email = model.Email;
        candidate.PhoneNumber = model.PhoneNumber;
        candidate.Address = model.Address;
        candidate.Organization = model.Organization;
        candidate.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Da cap nhat ho so thi sinh.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator,Manager,ExamStaff")]
    public async Task<IActionResult> Export()
    {
        var rows = await _db.Candidates.AsNoTracking().OrderBy(x => x.CandidateCode).ToListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Danh sach thi sinh");
        ws.Cell(1,1).Value="Ma thi sinh";
        ws.Cell(1,2).Value="Ho va ten";
        ws.Cell(1,3).Value="Ngay sinh";
        ws.Cell(1,4).Value="Gioi tinh";
        ws.Cell(1,5).Value="CCCD/CMND";
        ws.Cell(1,6).Value="Email";
        ws.Cell(1,7).Value="So dien thoai";
        ws.Cell(1,8).Value="Dia chi";
        ws.Cell(1,9).Value="Don vi";
        ws.Cell(1,10).Value="Trang thai";
        for(var i=0;i<rows.Count;i++)
        {
            var r=rows[i];var c=i+2;
            ws.Cell(c,1).Value=r.CandidateCode;ws.Cell(c,2).Value=r.FullName;
            ws.Cell(c,3).Value=r.DateOfBirth?.ToString("dd/MM/yyyy");ws.Cell(c,4).Value=r.Gender;
            ws.Cell(c,5).Value=r.IdentityNumber;ws.Cell(c,6).Value=r.Email;
            ws.Cell(c,7).Value=r.PhoneNumber;ws.Cell(c,8).Value=r.Address;
            ws.Cell(c,9).Value=r.Organization;ws.Cell(c,10).Value=r.IsActive?"Hoat dong":"Ngung";
        }
        ws.RangeUsed()!.Style.Alignment.WrapText=true;ws.Columns().AdjustToContents();
        ws.Row(1).Style.Font.Bold=true;
        using var stream=new MemoryStream();wb.SaveAs(stream);
        return File(stream.ToArray(),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","DanhSachThiSinh_DEMO.xlsx");
    }

    [Authorize(Roles="Administrator,Manager,ExamStaff")]
    public IActionResult ExcelTemplate()
    {
        using var wb=new XLWorkbook();
        var ws=wb.AddWorksheet("Thi sinh");
        ws.Cell(1,1).Value="Ma thi sinh";ws.Cell(1,2).Value="Ho va ten";ws.Cell(1,3).Value="Ngay sinh";
        ws.Cell(1,4).Value="Gioi tinh";ws.Cell(1,5).Value="CCCD/CMND";ws.Cell(1,6).Value="Email";
        ws.Cell(1,7).Value="So dien thoai";ws.Cell(1,8).Value="Dia chi";ws.Cell(1,9).Value="Don vi";
        ws.Cell(2,1).Value="DEMO-TS-NEW";ws.Cell(2,2).Value="Thi sinh Mau";ws.Cell(2,3).Value="01/01/1995";
        ws.Cell(2,4).Value="Nam";ws.Cell(2,5).Value="DEMO000001";ws.Cell(2,6).Value="mau@example.invalid";
        ws.Cell(2,7).Value="0900000001";ws.Cell(2,8).Value="Dia chi DEMO";ws.Cell(2,9).Value="Don vi DEMO";
        ws.RangeUsed()!.Style.Alignment.WrapText=true;ws.Columns().AdjustToContents();
        using var stream=new MemoryStream();wb.SaveAs(stream);
        return File(stream.ToArray(),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","MauImportThiSinh_DEMO.xlsx");
    }

    [Authorize(Roles="Administrator,Manager,ExamStaff")]
    public IActionResult Import() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles="Administrator,Manager,ExamStaff")]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if(file==null||file.Length==0)
        {
            TempData["Success"]="Chua chon file Excel.";
            return RedirectToAction(nameof(Import));
        }
        if(!file.FileName.EndsWith(".xlsx",StringComparison.OrdinalIgnoreCase))
        {
            TempData["Success"]="Chi ho tro file .xlsx.";
            return RedirectToAction(nameof(Import));
        }
        var success=0;var duplicate=0;var invalid=0;
        await using var stream=file.OpenReadStream();
        using var wb=new XLWorkbook(stream);
        var ws=wb.Worksheets.First();
        var lastRow=ws.LastRowUsed()?.RowNumber()??1;
        await using var transaction=await _db.Database.BeginTransactionAsync();
        for(var row=2;row<=lastRow;row++)
        {
            var code=ws.Cell(row,1).GetString().Trim();
            var name=ws.Cell(row,2).GetString().Trim();
            if(string.IsNullOrWhiteSpace(code)||string.IsNullOrWhiteSpace(name)){invalid++;continue;}
            if(await _db.Candidates.AnyAsync(x=>x.CandidateCode==code)){duplicate++;continue;}
            var idNumber=ws.Cell(row,5).GetString().Trim();
            if(!string.IsNullOrWhiteSpace(idNumber)&&await _db.Candidates.AnyAsync(x=>x.IdentityNumber==idNumber)){duplicate++;continue;}
            DateTime? dob=null;
            var dobText=ws.Cell(row,3).GetString();
            if(DateTime.TryParse(dobText,out var parsed))dob=parsed;
            _db.Candidates.Add(new Candidate
            {
                CandidateCode=code,FullName=name,DateOfBirth=dob,
                Gender=ws.Cell(row,4).GetString(),IdentityNumber=idNumber,
                Email=ws.Cell(row,6).GetString(),PhoneNumber=ws.Cell(row,7).GetString(),
                Address=ws.Cell(row,8).GetString(),Organization=ws.Cell(row,9).GetString(),
                IsActive=true,IsDemoData=code.StartsWith("DEMO-",StringComparison.OrdinalIgnoreCase),
                CreatedAt=DateTime.UtcNow
            });
            success++;
        }
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"]=$"Import hoan tat: thanh cong {success}, trung {duplicate}, loi {invalid}.";
        return RedirectToAction(nameof(Index));
    }
}
