using AutoMapper;
using Library_Management_System.DTO.Author;
using Library_Management_System.DTO.Book;
using Library_Management_System.DTO.Borrowing;
using Library_Management_System.DTO.Category;
using Library_Management_System.Models;

namespace Library_Management_System.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            #region MapsForCategory
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();
            CreateMap<Category, GetCategoryDto>();
            #endregion

            #region MapsForBorrowing
            CreateMap<CreateBorrowingDto, Borrowing>();
            CreateMap<Borrowing, GetBorrowingDto>();
            #endregion

            #region MapsForBook
            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();
            CreateMap<Book, GetBookDto>();
            #endregion

            #region MapsForAuthor
            CreateMap<CreateAuthorDto, Author>();
            CreateMap<UpdateAuthorDto, Author>();
            CreateMap<Author, GetAuthorDto>();
            #endregion
        }
    }
}
