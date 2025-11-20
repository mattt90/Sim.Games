using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sim.Games.Data.Entities;
using Sim.Games.Data.Models;

namespace Sim.Games.Web.Extensions;

public static class MinimalApiExtensions
{
   public static void MapEndpoints<T>(this WebApplication? webApplication) where T : BaseModel<T>
   {
        if (webApplication == null)
        {
            return;
        }

        var routeMap = webApplication.MapGroup($"/api/{typeof(T).Name}");

        routeMap.MapPost(
            string.Empty,
            async ([FromBody] T entity, GameDbContext context) =>
        {
            entity.Id = 0;
            await context.Set<T>().AddAsync(entity);
            await context.SaveChangesAsync();
            return Results.Created($"/api/{typeof(T).Name}/{entity.Id}", entity);
        });

        routeMap.MapGet(
            string.Empty,
            async (GameDbContext context) =>
        {
            return Results.Ok(await context.Set<T>().ToListAsync());
        });

        routeMap.MapGet(
            "/{id}",
            async ([FromRoute] int id, GameDbContext context) =>
        {
            var entity = await context.Set<T>().FindAsync(id);
            if (entity is T)
            {
                return Results.Ok(entity);
            }
        
            return Results.NotFound();
        });

        routeMap.MapPut(
            "/{id}",
            async ([FromRoute] int id, [FromBody] T entity, GameDbContext context) =>
            {
                entity.Id = id;
                var existingEntity = await context.Set<T>().FindAsync(id);

                if (existingEntity is null)
                {
                    return Results.NotFound();
                }

                existingEntity.Map(entity);

                await context.SaveChangesAsync();

                return Results.NoContent();
            });

        routeMap.MapDelete(
            "/{id}",
            async ([FromRoute] int id, GameDbContext context) =>
        {
            if (await context.Set<T>().FindAsync(id) is T entity)
            {
                context.Set<T>().Remove(entity);
                await context.SaveChangesAsync();
                return Results.NoContent();
            }

            return Results.NotFound();
        });
   }
}