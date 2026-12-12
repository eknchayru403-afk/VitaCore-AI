using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Data
{
    public interface IRepository<T> where T : TemelVarlik
    {
        List<T> TumunuGetir();
        List<T> Filtrele(Expression<Func<T, bool>> kosul);
        T? IdIleGetir(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }
}