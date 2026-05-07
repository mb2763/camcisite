using System.ComponentModel.DataAnnotations;

namespace By.Entities.Ayarlar;
public class MailAyar {
    [Key] public Guid? Id { get; set; }
    [StringLength(50)] public string MailKodu { get; set; }
    [StringLength(100)] public string Host { get; set; }
    [StringLength(10)] public string Port { get; set; }
    [StringLength(150)] public string MailAdres { get; set; }
    [StringLength(250)] public string Pass { get; set; }
    [StringLength(100)] public string DisplayName { get; set; }
    public bool EnableSsl { get; set; }
    [StringLength(250)] public string Aciklama { get; set; }
    [StringLength(500)] public string Konu { get; set; }
    [StringLength(8000)] public string Body { get; set; }

}
