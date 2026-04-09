using System;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(DataContext context) : ICategoryRepository
{
    public async Task<List<Category>> GetAllAsync()
    {
        return await context.Categories.Include(c => c.Rooms).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await context.Categories.Include(c => c.Rooms).FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        return await context.Categories.AnyAsync(c => c.Name == name && c.Id != excludeId);
    }

    public async Task<bool> HasRoomsAsync(int categoryId)
    {
        return await context.Rooms.AnyAsync(r => r.CategoryId == categoryId);
    }

    public async Task AddAsync(Category category) => await context.Categories.AddAsync(category);
    public void Update(Category category) => context.Categories.Update(category);
    public void Delete(Category category) => context.Categories.Remove(category);
    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}