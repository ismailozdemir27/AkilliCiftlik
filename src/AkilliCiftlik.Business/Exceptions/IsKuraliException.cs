namespace AkilliCiftlik.Business.Exceptions;

/// <summary>İş kuralı ihlallerinde fırlatılır; arayüz bu hatayı kullanıcıya uyarı olarak gösterir.</summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }
}

/// <summary>Girdi doğrulama hataları. Birden fazla hata mesajını bir arada taşır (kalıtım).</summary>
public class DogrulamaException : IsKuraliException
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaException(IEnumerable<string> hatalar)
        : base("Lütfen aşağıdaki alanları kontrol edin:\n• " + string.Join("\n• ", hatalar))
    {
        Hatalar = hatalar.ToList();
    }
}
