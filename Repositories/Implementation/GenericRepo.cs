using HotelManagementSystem.Models;
using HotelManagementSystem.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Repositories.Implementation
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly MyContext _context;

        public GenericRepo(MyContext context)
        {
            _context = context;
        }

        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }

        public List<T> GetAll()
        {
            var data = _context.Set<T>().ToList();
            return data;
        }

        public T GetById(int id)
        {
            var data = _context.Set<T>().Find(id);
            return data;
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }
    }
}