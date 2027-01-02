using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.ViewModels;

public class ContactViewModel
{
    [Required(ErrorMessage = "Ad soyad gereklidir.")]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "Mesaj gereklidir.")]
    [MinLength(10, ErrorMessage = "Mesaj en az 10 karakter olmalıdır.")]
    [MaxLength(5000)]
    public string Message { get; set; } = string.Empty;

    public bool ConsentGiven { get; set; } = false;

    // Anti-spam honeypot (must stay empty)
    public string? Website { get; set; }

    // Anti-spam minimum submit timer (unix epoch seconds)
    public long FormLoadedAt { get; set; }
}
