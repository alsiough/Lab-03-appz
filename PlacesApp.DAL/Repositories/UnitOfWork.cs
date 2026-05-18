using PlacesApp.DAL.EF;
using PlacesApp.DAL.Entities;
using PlacesApp.DAL.Interfaces;

namespace PlacesApp.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private IRepository<UserEntity> _users;
        private IRepository<PlaceEntity> _places;
        private IRepository<ReviewEntity> _reviews;
        private IRepository<QuestionEntity> _questions;
        private IRepository<AnswerEntity> _answers;

        public UnitOfWork()
        {
            _context = new AppDbContext();
        }

        public IRepository<UserEntity> Users => _users ??= new GenericRepository<UserEntity>(_context);
        public IRepository<PlaceEntity> Places => _places ??= new GenericRepository<PlaceEntity>(_context);
        public IRepository<ReviewEntity> Reviews => _reviews ??= new GenericRepository<ReviewEntity>(_context);
        public IRepository<QuestionEntity> Questions => _questions ??= new GenericRepository<QuestionEntity>(_context);
        public IRepository<AnswerEntity> Answers => _answers ??= new GenericRepository<AnswerEntity>(_context);

        public void Save() => _context.SaveChanges();
        public void Dispose() => _context.Dispose();
    }
}