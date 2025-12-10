using System.Text.Json;

namespace TPTodo_filtre.Services
{
    public class SessionManagerService : ISessionManagerService
    {

        public void Add(string key, object obj, HttpContext context)
        {
            //Sérialisation = convertir un objet en texte
            //liste--> string --JSon
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);
        }

        public T Get<T>(string key, HttpContext context)
        {

            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }
    }
}
