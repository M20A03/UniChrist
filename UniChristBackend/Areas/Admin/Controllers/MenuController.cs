using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="ADMIN"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class MenuController(UniChristDbContext db):Controller
{
    [HttpGet("/admin/menu")]
    public async Task<IActionResult> Index(CancellationToken ct)=>View(new CafeteriaMenuAdminPage(
        await db.CafeteriaItems.AsNoTracking().Include(x=>x.Vendor).OrderBy(x=>x.VendorId).ThenBy(x=>x.ItemName).Take(500).ToListAsync(ct),
        await db.CafeteriaPhotos.AsNoTracking().Select(x=>x.ItemId).ToListAsync(ct)));
    private IActionResult Feedback(bool ok,string message){TempData[ok?"Success":"Error"]=message;return RedirectToAction(nameof(Index));}
    [HttpPost("/admin/menu/update"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id,string? name,string? category,decimal price,int stock,CancellationToken ct)
    {
        name=name?.Trim();category=category?.Trim();
        if(!ModelState.IsValid||string.IsNullOrWhiteSpace(name)||name.Length>100||string.IsNullOrWhiteSpace(category)||category.Length>50||price<0||price>10000||decimal.Round(price,2)!=price||stock<0||stock>10000)
            return Feedback(false,"Invalid item details.");
        var item=await db.CafeteriaItems.FindAsync(new object[]{id},ct);
        if(item==null)return NotFound();
        item.ItemName=name;item.Category=category;item.Price=price;item.CurrentStockQty=stock;item.IsAvailable=stock>0;
        try{await db.SaveChangesAsync(ct);return Feedback(true,"Project menu updated.");}
        catch(DbUpdateException){return Feedback(false,"Menu changed or could not be saved. Refresh and retry.");}
    }
    [HttpPost("/admin/menu/photo"),ValidateAntiForgeryToken,RequestSizeLimit(1200000)]
    public async Task<IActionResult> Photo(int id,IFormFile? file,CancellationToken ct)
    {
        if(file==null||file.Length<8||file.Length>1000000||!await db.CafeteriaItems.AnyAsync(x=>x.ItemId==id,ct))
            return Feedback(false,"Select a JPEG or PNG image up to 1 MB.");
        using var ms=new MemoryStream();await file.CopyToAsync(ms,ct);var bytes=ms.ToArray();
        bool jpeg=bytes[0]==255&&bytes[1]==216&&bytes[2]==255;
        bool png=bytes.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10});
        if(!jpeg&&!png)return Feedback(false,"Unsupported image. Only JPEG and PNG are permitted.");
        var photo=await db.CafeteriaPhotos.FindAsync(new object[]{id},ct);
        if(photo==null){photo=new CafeteriaPhoto{ItemId=id};db.CafeteriaPhotos.Add(photo);}
        photo.Bytes=bytes;photo.MimeType=jpeg?"image/jpeg":"image/png";
        try{await db.SaveChangesAsync(ct);return Feedback(true,"Project menu photo saved.");}
        catch(DbUpdateException){return Feedback(false,"Photo could not be saved.");}
    }
}
