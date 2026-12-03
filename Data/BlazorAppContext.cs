using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class BlazorAppContext(DbContextOptions<BlazorAppContext> options) : IdentityDbContext<BlazorApp.Data.ApplicationUser>(options)
{
}
