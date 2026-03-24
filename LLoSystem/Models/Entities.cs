using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LLoSystem.Models;

[Table("活动总系统")]
public class 活动总系统
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("system_id")]
    public int SystemId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("system_name")]
    public string SystemName { get; set; } = string.Empty;

    [MaxLength(200)]
    [Column("description")]
    public string? Description { get; set; }

    public ICollection<地区> 地区s { get; set; } = new List<地区>();
}

[Table("地区")]
public class 地区
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("region_id")]
    public int RegionId { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("region_name")]
    public string RegionName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("region_desc")]
    public string? RegionDesc { get; set; }

    [Column("system_id")]
    public int SystemId { get; set; }

    [ForeignKey("SystemId")]
    public 活动总系统? 活动总系统 { get; set; }

    public ICollection<主办方> 主办方s { get; set; } = new List<主办方>();
    public ICollection<LLO活动> LLO活动s { get; set; } = new List<LLO活动>();
}

[Table("主办方")]
public class 主办方
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("sponsor_id")]
    public int SponsorId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("position")]
    public string? Position { get; set; }

    [MaxLength(100)]
    [Column("contact_address")]
    public string? ContactAddress { get; set; }

    [MaxLength(20)]
    [Column("phone")]
    public string? Phone { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("username")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("region_id")]
    public int RegionId { get; set; }

    [ForeignKey("RegionId")]
    public 地区? 地区 { get; set; }

    public ICollection<LLO活动> LLO活动s { get; set; } = new List<LLO活动>();
}

[Table("LLO_活动")]
public class LLO活动
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("activity_id")]
    public int ActivityId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("time")]
    public DateTime Time { get; set; }

    [Column("ticket_price")]
    [MaxLength(10)]
    public decimal? TicketPrice { get; set; }

    [Column("region_id")]
    public int RegionId { get; set; }

    [Column("sponsor_id")]
    public int SponsorId { get; set; }

    [ForeignKey("RegionId")]
    public 地区? 地区 { get; set; }

    [ForeignKey("SponsorId")]
    public 主办方? 主办方 { get; set; }

    public ICollection<查看记录> 查看记录s { get; set; } = new List<查看记录>();
}

[Table("参与者")]
public class 参与者
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("user_name")]
    public string UserName { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("contact_info")]
    public string? ContactInfo { get; set; }

    [MaxLength(20)]
    [Column("role")]
    public string? Role { get; set; } = "普通用户";

    public ICollection<查看记录> 查看记录s { get; set; } = new List<查看记录>();
}

[Table("查看记录")]
public class 查看记录
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("view_id")]
    public int ViewId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("activity_id")]
    public int ActivityId { get; set; }

    [Column("view_time")]
    public DateTime? ViewTime { get; set; }

    [ForeignKey("UserId")]
    public 参与者? 参与者 { get; set; }

    [ForeignKey("ActivityId")]
    public LLO活动? LLO活动 { get; set; }
}
