using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;

public sealed class ProjectAccountsService(UniChristDbContext db,IPasswordService passwords)
{
    public static readonly string[] ManagedRoles=["STUDENT","FACULTY","HOD","MEDICAL_STAFF","SECURITY_STAFF","VENDOR","PRINT_STAFF"];
    private static bool ValidPassword(string? password)=>password is {Length:>=16 and <=128};
    private static bool ValidIdentity(string? id)=>id is {Length:>=3 and <=50}&&id.All(c=>char.IsAsciiLetterOrDigit(c)||c=='-'||c=='_');
    private async Task<Role> RoleAsync(string name,CancellationToken ct)
    {
        var role=await db.Roles.SingleOrDefaultAsync(x=>x.RoleName==name,ct);
        if(role!=null)return role;
        role=new Role{RoleName=name};db.Roles.Add(role);return role;
    }
    public async Task<bool> BootstrapAsync(string? identity,string? password,CancellationToken ct)
    {
        if(await db.Users.AnyAsync(x=>x.Role!.RoleName=="ADMIN",ct))return false;
        if(!ValidIdentity(identity)||!ValidPassword(password))throw new InvalidOperationException("Provide a valid project-admin identifier and strong password.");
        var email=identity!.ToLowerInvariant()+"@example.invalid";
        if(await db.Users.AnyAsync(x=>x.RegisterNumber==identity||x.Email==email,ct))throw new InvalidOperationException("Project administrator identity already exists.");
        var user=new User{RegisterNumber=identity,FullName="Project administrator",Email=email,Role=await RoleAsync("ADMIN",ct)};
        user.PasswordHash=passwords.HashPassword(user,password!);db.Users.Add(user);await db.SaveChangesAsync(ct);return true;
    }
    public async Task<bool> CreateAsync(string? identity,string? name,string? role,int? department,string? section,int semester,string? password,CancellationToken ct)
    {
        identity=identity?.Trim();name=name?.Trim();section=section?.Trim();
        if(!ValidIdentity(identity)||string.IsNullOrWhiteSpace(name)||name.Length>120||!ManagedRoles.Contains(role)||!ValidPassword(password))return false;
        var email=identity!.ToLowerInvariant()+"@example.invalid";
        if(await db.Users.AnyAsync(x=>x.RegisterNumber==identity||x.Email==email,ct))return false;
        bool academic=role is "STUDENT" or "FACULTY" or "HOD";
        if(academic&&(!department.HasValue||!await db.Departments.AnyAsync(x=>x.DeptId==department,ct)))return false;
        if(role=="STUDENT"&&(string.IsNullOrWhiteSpace(section)||section.Length>20||semester<1||semester>12))return false;
        var user=new User{RegisterNumber=identity,FullName=name,Email=email,Role=await RoleAsync(role!,ct)};
        user.PasswordHash=passwords.HashPassword(user,password!);
        if(role=="STUDENT")db.Students.Add(new Student{User=user,DeptId=department!.Value,ClassSection=section!,Semester=semester,BatchYear="PROJECT"});
        else if(role is "FACULTY" or "HOD")db.Faculties.Add(new Faculty{User=user,DeptId=department!.Value,Designation=role=="HOD"?"Project department lead":"Project faculty"});
        else db.Users.Add(user);
        return await Save(ct);
    }
    public async Task<bool> SetActiveAsync(int actor,int id,bool active,CancellationToken ct)
    {
        if(actor==id)return false;
        var user=await db.Users.Include(x=>x.Role).SingleOrDefaultAsync(x=>x.UserId==id,ct);
        if(user==null||user.Role?.RoleName=="ADMIN")return false;
        user.IsActive=active;return await Save(ct);
    }
    private async Task<bool> Save(CancellationToken ct){try{await db.SaveChangesAsync(ct);return true;}catch(DbUpdateException){db.ChangeTracker.Clear();return false;}}
}
