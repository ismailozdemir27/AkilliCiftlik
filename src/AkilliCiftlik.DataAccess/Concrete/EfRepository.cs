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
public class EfRepository<T> : IRepository<T> where T : BaseEntity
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
        // Yalnızca ana kayıt eklenir; ilişkili nesneler (ör. Irk) yeniden eklenmeye çalışılmaz.
        db.Entry(varlik).State = EntityState.Added;
        db.SaveChanges();
    }

    public virtual void Guncelle(T varlik)
    {
        using var db = BaglamOlustur();
        db.Entry(varlik).State = EntityState.Modified;
        db.Entry(varlik).Property(x => x.OlusturmaTarihi).IsModified = false;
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
