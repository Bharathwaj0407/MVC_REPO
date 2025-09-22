using codefirstapproachday2.Interface;
using codefirstapproachday2.Models;
using Microsoft.EntityFrameworkCore;

namespace codefirstapproachday2.Repository
{
    public class BookRepository : IBookAuthor<Book>
    {
        private readonly BookAuthorContext _context;

        public BookRepository(BookAuthorContext context)
        {
            _context = context;
        }

        public Task<Book> add(Book t)
        {
            throw new NotImplementedException();
        }

       

        public async Task<IEnumerable<Book>> GetAll()
        {
            
            return await _context.Books.Include(b => b.author).ToListAsync();
        }

        public Task<Book> Getbyid(int id)
        {
            throw new NotImplementedException();
        }


        public async Task<bool> Create(Book entity)
        {
            _context.Books.Add(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
