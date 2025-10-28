using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wordle.Data;
using System;
using System.Linq;

namespace Wordle.Models
{

    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new WordleContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<WordleContext>>()))
            {
                // Look for any words.
                if (context.Word.Any())
                {
                    return;   // DB has been seeded
                }
                context.Word.AddRange(
                    new Word
                    {
                        letters = "apple",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "water",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "bread",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "house",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "chair",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "light",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "money",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "music",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "cloud",
                        length = 5,
                        created = DateTime.Now
                    }, new Word
                    {
                        letters = "green",
                        length = 5,
                        created = DateTime.Now
                    }

                );
                context.SaveChanges();
            }
        }
    }
}