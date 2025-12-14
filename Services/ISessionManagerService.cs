namespace CorrectionTodo.Services
{
    public interface ISessionManagerService
    {
        public void SaveObjectToSession(string key, object obj, HttpContext context);
        public T GetObjectsFromSession<T>(string key, HttpContext context);
    }
}
