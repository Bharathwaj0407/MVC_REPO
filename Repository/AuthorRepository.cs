using codefirstapproachday2.Interface;
using codefirstapproachday2.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace codefirstapproachday2.Repository
{
    public class AuthorRepository : IBookAuthor<Author>
    {
        private readonly BookAuthorContext _context;

        public AuthorRepository(BookAuthorContext context)
        {
            _context = context;
        }

        public Task<Author> add(Author t)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Author>> GetAll()
        {

            IEnumerable<Author> lsathurs = await _context.Authors.ToListAsync();
            return lsathurs;

        }

        //public Task<Author> Getbyid(int id)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<Author> Getbyid(int id)
        {
            return await _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);
        }


        public async Task<bool> Create(Author entity)
        {
            _context.Authors.Add(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }


        public async Task<bool> Delete(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return false;

            _context.Authors.Remove(author);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

    }
}



