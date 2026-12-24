using LibraryManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.DataAccess;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

        if (!await dbContext.Authors.AnyAsync())
        {
            List<Author> authors =
            [
                new Author { FirstName = "Jane", LastName = "Austen", YearOfBirth = 1775 },
                new Author { FirstName = "Charles", LastName = "Dickens", YearOfBirth = 1812 },
                new Author { FirstName = "Fyodor", LastName = "Dostoevsky", YearOfBirth = 1821 },
                new Author { FirstName = "Jules", LastName = "Verne", YearOfBirth = 1828 },
                new Author { FirstName = "George", LastName = "Orwell", YearOfBirth = 1903 }
            ];

            dbContext.Authors.AddRange(authors);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Categories.AnyAsync())
        {
            List<Category> categories =
            [
                new Category { Name = "Fiction" },
                new Category { Name = "Science Fiction" },
                new Category { Name = "Fantasy" },
                new Category { Name = "Biography" },
                new Category { Name = "History" }
            ];

            dbContext.Categories.AddRange(categories);
            await dbContext.SaveChangesAsync();
        }
    }
}