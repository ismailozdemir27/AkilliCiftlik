using AkilliCiftlik.Business.Validation;
using AkilliCiftlik.DataAccess.Abstract;
using AkilliCiftlik.DataAccess.Concrete;
using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.Business.Services;

public interface IServis<T> where T : BaseEntity, new()
{
    List<T> Listele();
    T? Getir(int id);
    void Kaydet(T varlik);
    void Sil(int id);
}

/// <summary>
/// Tüm servislerin ortak atası. Ekle/güncelle/sil akışı burada; her servis kendine özel kuralları
/// virtual "kanca" metotlarını ezerek (override) ekler.
/// </summary>
public abstract class ServisBase<T> : IServis<T> where T : BaseEntity, new()
{
    protected IRepository<T> Repo { get; }
    private readonly IDogrulayici<T> _dogrulayici;

    protected ServisBase(IDogrulayici<T> dogrulayici, IRepository<T>? repo = null)
    {
        _dogrulayici = dogrulayici;
        Repo = repo ?? new EfRepository<T>();
    }

    public virtual List<T> Listele() => Repo.Listele();

    public virtual T? Getir(int id) => Repo.Getir(id);

    /// <summary>Id 0 ise ekler, değilse günceller.</summary>
    public void Kaydet(T varlik)
    {
        _dogrulayici.Dogrula(varlik);
        if (varlik.Id == 0)
        {
            EklemedenOnce(varlik);
            Repo.Ekle(varlik);
            EklendiktenSonra(varlik);
        }
        else
        {
            GuncellemedenOnce(varlik);
            Repo.Guncelle(varlik);
            GuncellendiktenSonra(varlik);
        }
    }

    public void Sil(int id)
    {
        SilmedenOnce(id);
        Repo.Sil(id);
    }

    // Kontroller "önce" kancalarında yapılır (hata fırlatıp kaydı engelleyebilir),
    // diğer tablolara yansıyan değişiklikler kayıt başarılı olduktan sonra "sonra" kancalarında yapılır.
    protected virtual void EklemedenOnce(T varlik) { }
    protected virtual void EklendiktenSonra(T varlik) { }
    protected virtual void GuncellemedenOnce(T varlik) { }
    protected virtual void GuncellendiktenSonra(T varlik) { }
    protected virtual void SilmedenOnce(int id) { }
}
