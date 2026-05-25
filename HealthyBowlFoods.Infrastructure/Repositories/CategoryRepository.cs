using HealthyBowlFoods.Application;
using HealthyBowlFoods.Domain;
using HealthyBowlFoods.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthyBowlFoods.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        this._context = context;
    }

    public async Task<Category> AddCategoryAsync(Category category)
    {
        try
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding new category: {ex.Message}");

            throw new ApplicationException("Could no save the category to the database/.", ex);
        }
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        try
        {
            return await _context.Categories.ToListAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting all categories: {ex.Message}");

            // Return an empty list in case of an error
            return new List<Category>();
        }
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        try
        {
            return await _context.Categories.FindAsync(id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error finding category {id} : {ex.Message}");

            return null;
        }
    }
}