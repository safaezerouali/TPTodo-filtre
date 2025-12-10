namespace TPTodo_filtre.Services
{
    public interface ISessionManagerService//Interface responsable de la gestion de la session.
    {
        // Enregistrer un objet sous forme JSON dans la session
        public void Add(string key, object obj, HttpContext context);
        // Lire et désérialiser un objet depuis la session
        public T Get<T>(string key, HttpContext context);

    }
}
