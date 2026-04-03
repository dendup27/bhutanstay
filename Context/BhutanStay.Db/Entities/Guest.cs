using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("guest")]
public partial class Guest : BaseEntity
{
    [Column("first_name"), MaxLength(50)]
    public string FirstName { get; set; }
    
    [Column("middle_name"), MaxLength(50)]
    public string MiddleName { get; set; }
    
    [Column("last_name"), MaxLength(50)]
    public string LastName { get; set; }
    
    [Column("gender_id")]
    public int GenderId { get; set; }
    
    [Column("birth_date")]
    public DateTime BirthDate { get; set; }
    
    [Column("email"), MaxLength(100)]
    public string Email { get; set; }
    
    [Column("phone_no"), MaxLength(50)]
    public string PhoneNo { get; set; }
    
    [Column("nationality"), MaxLength(100)]
    public string Nationality { get; set; }
    
    [Column("id_type")]
    public int IdType { get; set; }
    
    [Column("id_number"), MaxLength(100)]
    public string IdNumber { get; set; }
    
    [Column("address"), MaxLength(500)]
    public string Address { get; set; }
    
    [Column("note")]
    public string Note { get; set; }
    
    [Column("total_booking")]
    public int TotalBooking { get; set; }
    
    [Column("total_spent")]
    public decimal TotalSpent { get; set; }
}

public class GuestConfiguration : TypeConfiguration<Guest>;