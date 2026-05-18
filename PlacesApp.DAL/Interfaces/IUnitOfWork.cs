using System;
using PlacesApp.DAL.Entities;

namespace PlacesApp.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<UserEntity> Users { get; }
        IRepository<PlaceEntity> Places { get; }
        IRepository<ReviewEntity> Reviews { get; }
        IRepository<QuestionEntity> Questions { get; }
        IRepository<AnswerEntity> Answers { get; }
        void Save();
    }
}