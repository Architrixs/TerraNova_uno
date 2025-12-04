using TerraNova.Models;

namespace TerraNova.Presentation;

public class SecondModel
{
    public Entity? Entity { get; }

    public SecondModel(Entity? entity=default)
    {
        Entity = entity;
    }
}