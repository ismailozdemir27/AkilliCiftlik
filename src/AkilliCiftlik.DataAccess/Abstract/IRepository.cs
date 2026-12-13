using System.Linq.Expressions;
using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.DataAccess.Abstract;

/// <summary>
/// Generic repository arayüzü. T yalnızca BaseEntity'den türeyen sınıflar olabilir (generic kısıt).
/// </summary>
public interface IRepository<T> where T : BaseEntity, new()
{
    List<T> Listele(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] dahilEt);
    T? Getir(int id, params Expression<Func<T, object?>>[] dahilEt);
    bool VarMi(Expression<Func<T, bool>> kosul);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(int id);
}
