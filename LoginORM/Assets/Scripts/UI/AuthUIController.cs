using System.Text;
using TMPro;
using UnityEngine;

public class AuthUIController : MonoBehaviour
{
    [Header("DB")]
    [SerializeField] private DatabaseService db;

    [Header("Register UI")]
    [SerializeField] private TMP_InputField regNombre;
    [SerializeField] private TMP_InputField regEmail;
    [SerializeField] private TMP_InputField regPassword;
    [SerializeField] private TMP_Text regStatus;

    [Header("Login UI")]
    [SerializeField] private TMP_InputField logEmail;
    [SerializeField] private TMP_InputField logPassword;
    [SerializeField] private TMP_Text logStatus;

    [Header("Listado UI")]
    [SerializeField] private TMP_Text listText;

    private void Awake()
    {
        db.Init();
        RefreshList(); 
    }

    // ====== REGISTER ======
    public void OnClickRegister()
    {
        string nombre = regNombre.text.Trim();
        string email = regEmail.text.Trim();
        string pass = regPassword.text;

        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            regStatus.text = "Rellena todos los campos.";
            return;
        }

        if (db.GetUsuarioByEmail(email) != null)
        {
            regStatus.text = "Ese email ya está registrado.";
            return;
        }

        db.AddUsuario(nombre, email, pass);
        regStatus.text = "Registrado correctamente";

        regNombre.text = "";
        regEmail.text = "";
        regPassword.text = "";

        RefreshList();
    }

    // ====== LOGIN ======
    public void OnClickLogin()
    {
        string email = logEmail.text.Trim();
        string pass = logPassword.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            logStatus.text = "Rellena email y contraseña.";
            return;
        }

        bool ok = db.CheckLogin(email, pass);
        logStatus.text = ok ? "Login OK" : "Credenciales incorrectas";
    }

    // ====== LISTAR USUARIOS ======
    public void OnClickListUsuarios()
    {
        RefreshList();
    }

    private void RefreshList()
    {
        var usuarios = db.GetUsuarios();

        if (usuarios.Count == 0)
        {
            listText.text = "(No hay usuarios)";
            return;
        }

        StringBuilder sb = new StringBuilder();
        foreach (var u in usuarios)
        {
            sb.AppendLine($"{u.Id} - {u.Nombre} - {u.Email}");
        }

        listText.text = sb.ToString();
    }

    // ====== BORRAR USUARIOS ======
    public void OnClickDeleteUsuarios()
    {
        db.DeleteAllUsuarios(); 
        RefreshList();

        regStatus.text = "Usuarios borrados.";
        logStatus.text = "";
    }
}