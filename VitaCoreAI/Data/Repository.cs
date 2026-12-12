using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Data
{
    public class Repository<T> : IRepository<T> where T : TemelVarlik
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public List<T> TumunuGetir()
        {
            return _dbSet.AsNoTracking().ToList();
        }

        public List<T> Filtrele(Expression<Func<T, bool>> kosul)
        {
            return _dbSet.AsNoTracking().Where(kosul).ToList();
        }

        public T? IdIleGetir(int id)
        {
            return _dbSet.Find(id);
        }

        public void Ekle(T varlik)
        {
            _dbSet.Add(varlik);
            _context.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            _dbSet.Update(varlik);
            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            var kayit = _dbSet.Find(id);
            if (kayit != null)
            {
                _dbSet.Remove(kayit);
                _context.SaveChanges();
            }
        }
    }
}