using HealthyBowlFoods.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthyBowlFoods.Application;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllCategoriesAsync();

    Task<Category?> GetCategoryByIdAsync(int id);

    Task<Category> AddCategoryAsync(Category category);
}