using Newtonsoft.Json;

namespace MvcCoreSession.Helpers
{
    public class HelperJsonSession
    {

        public static string SerializeObject<T>(T data)
        {
            //Convertimos el objeto a string mediante newton
            string json = JsonConvert.SerializeObject(data);
            return json;

        }

        public static T DeserializeObject<T>(string data)
        {

            T objeto = JsonConvert.DeserializeObject<T>(data);
            return objeto;

        }

    }
}
