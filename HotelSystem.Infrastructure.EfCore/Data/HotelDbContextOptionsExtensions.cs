using Microsoft.EntityFrameworkCore;

namespace HotelSystem.Infrastructure.EfCore.Data;

public static class HotelDbContextOptionsExtensions
{
    public static DbContextOptionsBuilder UseHotelNamingConvention(
        this DbContextOptionsBuilder optionsBuilder)
    {
        return optionsBuilder.UseSnakeCaseNamingConvention();
    }
}