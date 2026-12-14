using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UniChristBackend.Models;
[Table("phase3_cafeteria_photos")]
public sealed class CafeteriaPhoto
{
    [Key,DatabaseGenerated(DatabaseGeneratedOption.None)] public int ItemId {get;set;}
    public CafeteriaItem? Item {get;set;}
    [MaxLength(32)] public string MimeType {get;set;}="";
    [Column(TypeName="mediumblob")] public byte[] Bytes {get;set;}=[];
}
public sealed record CafeteriaMenuAdminPage(IReadOnlyList<CafeteriaItem> Items,IReadOnlyList<int> PhotoIds);
