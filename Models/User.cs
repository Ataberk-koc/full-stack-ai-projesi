namespace KonusarakOgrenBackend.Models
{
    public class User
    {
        // Kullanıcının veritabanı kimliği (Primary Key)
        public int Id { get; set; }
        
        // Kullanıcının rumuzu/takma adı
        public required string Nickname { get; set; } 
    }
}