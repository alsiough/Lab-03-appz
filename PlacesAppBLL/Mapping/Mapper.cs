using PlacesApp.BLL.DTOs;
using PlacesApp.DAL.Entities;

namespace PlacesApp.BLL.Mapping
{
    public static class Mapper
    {
        public static PlaceDTO ToDTO(this PlaceEntity entity)
        {
            if (entity == null) return null;
            return new PlaceDTO { Id = entity.Id, Name = entity.Name, Address = entity.Address };
        }

        public static QuestionDTO ToDTO(this QuestionEntity entity)
        {
            if (entity == null) return null;
            return new QuestionDTO { Id = entity.Id, Text = entity.Text };
        }
    }
}