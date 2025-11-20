using System.ComponentModel.DataAnnotations;

namespace Sim.Games.Data.Models;

public class BaseModel<T> where T : BaseModel<T>
{
    [Key]
    public int Id { get; set; }

    public virtual void Map(T body)
    {
        Id = body.Id;
    }
}