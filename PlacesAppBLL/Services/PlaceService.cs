using System;
using System.Collections.Generic;
using System.Linq;
using PlacesApp.BLL.DTOs;
using PlacesApp.BLL.Mapping;
using PlacesApp.DAL.Entities;
using PlacesApp.DAL.Interfaces;

namespace PlacesApp.BLL.Services
{
    public class PlaceService
    {
        private readonly IUnitOfWork _uow;

        public PlaceService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<PlaceDTO> GetAllPlaces()
        {
            return _uow.Places.GetAll().Select(p => p.ToDTO());
        }

        public void LeaveReview(int userId, int placeId, string text, string mediaPath = null)
        {
            var review = new ReviewEntity
            {
                UserId = userId,
                PlaceId = placeId,
                Text = text,
                MediaFilePath = mediaPath
            };
            _uow.Reviews.Add(review);
            _uow.Save();
        }

        public void AddQuestionToPlace(int userId, int placeId, string questionText)
        {
            var user = _uow.Users.GetById(userId);
            if (user == null || user.Role != UserRole.Manager)
            {
                throw new UnauthorizedAccessException("Тільки користувач з роллю «менеджер» може додавати запитання.");
            }

            var question = new QuestionEntity { PlaceId = placeId, Text = questionText };
            _uow.Questions.Add(question);
            _uow.Save();
        }

        public IEnumerable<QuestionDTO> GetQuestionsForPlace(int placeId)
        {
            return _uow.Questions.GetAll().Where(q => q.PlaceId == placeId).Select(q => q.ToDTO());
        }

        public void AnswerQuestion(int userId, int questionId, string answerText)
        {
            var answer = new AnswerEntity { UserId = userId, QuestionId = questionId, Text = answerText };
            _uow.Answers.Add(answer);
            _uow.Save();
        }
    }
}