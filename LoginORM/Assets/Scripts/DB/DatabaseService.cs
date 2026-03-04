using System.Collections.Generic;
using System.IO;
using System.Linq;
using SQLite4Unity3d;
using UnityEngine;

public class DatabaseService : MonoBehaviour
{
    private SQLiteConnection _database;
    private const string DbName = "usuarios.db";

    public void Init()
    {
        if (_database != null) return;

        string dbPath = Path.Combine(Application.persistentDataPath, DbName);
        _database = new SQLiteConnection(dbPath);

        _database.CreateTable<Usuario>();
    }

    private void OnDestroy()
    {
        if (_database != null)
        {
            _database.Close();
            _database = null;
        }
    }


    public Usuario AddUsuario(string nombre, string email, string password)
    {
        Usuario usuario = new Usuario
        {
            Nombre = nombre,
            Email = email,
            Password = password
        };

        _database.Insert(usuario);
        Debug.Log("Usuario añadido: " + usuario);
        return usuario;
    }

    public List<Usuario> GetUsuarios()
    {
        var usuarios = _database.Table<Usuario>().ToList();
        foreach (var u in usuarios) Debug.Log(u);
        return usuarios;
    }

    public Usuario GetUsuarioByEmail(string email)
    {
        return _database.Table<Usuario>()
                        .Where(u => u.Email == email)
                        .FirstOrDefault();
    }

    public bool CheckLogin(string email, string password)
    {
        var user = _database.Table<Usuario>()
                            .Where(u => u.Email == email && u.Password == password)
                            .FirstOrDefault();
        return user != null;
    }

    public void UpdateUsuario(Usuario usuario)
    {
        _database.Update(usuario);
        Debug.Log("Usuario actualizado: " + usuario);
    }

    public void DeleteUsuario(Usuario usuario)
    {
        _database.Delete(usuario);
        Debug.Log("Usuario eliminado: " + usuario);
    }

    public void DeleteAllUsuarios()
    {
        _database.DeleteAll<Usuario>();
        Debug.Log("Todos los usuarios eliminados de la base de datos.");
    }
}