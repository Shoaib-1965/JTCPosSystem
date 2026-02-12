using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Category management service implementation
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(JtcPosDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Category>> GetAllCategoriesAsync(bool activeOnly = true)
    {
        var query = _context.Categories.AsQueryable();
        if (activeOnly)
            query = query.Where(c => c.IsActive);
        
        return await query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int categoryId)
    {
        return await _context.Categories
            .Include(c => c.SubCategories.Where(s => s.IsActive))
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
    }

    public async Task<int> CreateCategoryAsync(Category category)
    {
        category.CreatedAt = DateTime.Now;
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Created category: {CategoryName} (ID: {CategoryId})", 
            category.CategoryName, category.CategoryId);
        
        return category.CategoryId;
    }

    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        var existing = await _context.Categories.FindAsync(category.CategoryId);
        if (existing == null)
            return false;

        existing.CategoryName = category.CategoryName;
        existing.Description = category.Description;
        existing.ParentCategoryId = category.ParentCategoryId;
        existing.DisplayOrder = category.DisplayOrder;
        existing.IsActive = category.IsActive;
        existing.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Updated category: {CategoryName} (ID: {CategoryId})", 
            category.CategoryName, category.CategoryId);
        
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int categoryId)
    {
        var category = await _context.Categories.FindAsync(categoryId);
        if (category == null)
            return false;

        // Check if category has products
        var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == categoryId && p.IsActive);
        if (hasProducts)
            throw new Exception("Cannot delete category with active products. Please move or delete products first.");

        // Soft delete
        category.IsActive = false;
        category.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Deleted category: {CategoryName} (ID: {CategoryId})", 
            category.CategoryName, categoryId);
        
        return true;
    }
}
