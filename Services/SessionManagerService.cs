using CorrectionTodo.Models;
using System.Text.Json;

namespace CorrectionTodo.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void SaveObjectToSession(string key,object obj,HttpContext context) {
            context.Session.SetString(key, JsonSerializer.Serialize(obj));
        }

        public T GetObjectsFromSession<T>(string key, HttpContext context)
        {

            string jsonData = context.Session.GetString(key);


            return JsonSerializer.Deserialize<T>(jsonData ?? "[]");
        }
    }
}
