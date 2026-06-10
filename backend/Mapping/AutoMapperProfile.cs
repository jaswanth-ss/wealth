using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using backend.Models.Domain;
using backend.Models.DTO;

namespace backend.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<UserModel, UserDTO>().ReverseMap();
            CreateMap<ExpenseModel, ExpenseDTO>().ReverseMap();
            CreateMap<ExpenseCategoryModel, ExpenseCategoryDTO>().ReverseMap();
            CreateMap<ExpensePaymentDTO, ExpensePaymentModel>().ReverseMap();
            CreateMap<ExpenseSummaryModel, ExpenseSummaryDTO>().ReverseMap();
            CreateMap<ExpensePlatformModel, ExpensePlatformDTO>().ReverseMap();
            CreateMap<ExpensePlatformModel, UpdateExpensePlatformDTO>().ReverseMap();
            CreateMap<UserModel, UpdateUserDTO>().ReverseMap();
            CreateMap<ExpenseModel, UpdateExpenseDTO>().ReverseMap();
        }

    }
}