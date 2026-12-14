using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UniChristBackend.Models;
[Table("phase3_cafeteria_checkouts")]
public sealed class CafeteriaCheckout
{
    public long Id {get;set;}
    public int UserId {get;set;}
    public User? User {get;set;}
    [Required,MaxLength(32)] public string RequestKey {get;set;}="";
    public int OrderId {get;set;}
    public CafeteriaOrder? Order {get;set;}
}
