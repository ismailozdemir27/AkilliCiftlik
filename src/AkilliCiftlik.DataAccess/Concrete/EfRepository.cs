using System.Linq.Expressions;
using AkilliCiftlik.DataAccess.Abstract;
using AkilliCiftlik.DataAccess.Context;
using AkilliCiftlik.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace AkilliCiftlik.DataAccess.Concrete;

/// <summary>
/// IRepository'nin Entity Framework Core ile gerçekleştirimi.
/// Her işlem kısa ömürlü bir DbContext ile yapılır (WinForms'ta önerilen yaklaşım).
/// </summary>
public class EfRepository<T> : IRepository<T> where T : BaseEntity, new()
{
    protected virtual CiftlikDbContext BaglamOlustur() => new();

    public virtual List<T> Listele(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] dahilEt)
    {
        using var db = BaglamOlustur();
        IQueryable<T> sorgu = db.Set<T>().AsNoTracking();
        foreach (var iliski in dahilEt)
            sorgu = sorgu.Include(iliski);
        if (filtre is not null)
            sorgu = sorgu.Where(filtre);
        return sorgu.OrderBy(x => x.Id).ToList();
    }

    public virtual T? Getir(int id, params Expression<Func<T, object?>>[] dahilEt)
    {
        using var db = BaglamOlustur();
        IQueryable<T> sorgu = db.Set<T>().AsNoTracking();
        foreach (var iliski in dahilEt)
            sorgu = sorgu.Include(iliski);
        return sorgu.FirstOrDefault(x => x.Id == id);
    }

    public bool VarMi(Expression<Func<T, bool>> kosul)
    {
        using var db = BaglamOlustur();
        return db.Set<T>().Any(kosul);
    }

    public virtual void Ekle(T varlik)
    {
        using var db = BaglamOlustur();
        // Yalnızca skaler alanlar kopyalanır; ilişkili nesneler (ör. Irk) yeniden eklenmeye çalışılmaz.
        var giris = db.Set<T>().Add(new T());
        giris.CurrentValues.SetValues(varlik);
        db.SaveChanges();
        varlik.Id = giris.Entity.Id;
        varlik.OlusturmaTarihi = giris.Entity.OlusturmaTarihi;
    }

    public virtual void Guncelle(T varlik)
    {
        using var db = BaglamOlustur();
        var mevcut = db.Set<T>().Find(varlik.Id)
            ?? throw new InvalidOperationException("Güncellenecek kayıt bulunamadı. Başka bir kullanıcı silmiş olabilir.");
        db.Entry(mevcut).CurrentValues.SetValues(varlik);
        db.Entry(mevcut).Property(x => x.OlusturmaTarihi).IsModified = false;
        db.SaveChanges();
    }

    public virtual void Sil(int id)
    {
        using var db = BaglamOlustur();
        var varlik = db.Set<T>().Find(id);
        if (varlik is null) return;
        db.Set<T>().Remove(varlik);
        db.SaveChanges();
    }
}
