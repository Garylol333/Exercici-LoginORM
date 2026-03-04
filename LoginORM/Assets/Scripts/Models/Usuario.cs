using SQLite4Unity3d;
using System;

[Serializable]
public class Usuario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nombre { get; set; }
    public string Email { get; set; }
    public string Password { get; set; } 

    public override string ToString()
    {
        return string.Format("Usuario: Id={0}, Nombre={1}, Email={2}", Id, Nombre, Email);
    }
}
