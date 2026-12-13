namespace eTeren.Database.Entities;

/// <summary>Lets the generic CRUD service find a row of any table by its key.</summary>
public interface IEntity
{
    int Id { get; set; }
}
