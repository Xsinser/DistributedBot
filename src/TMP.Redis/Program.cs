using StackExchange.Redis;

namespace TMP.Redis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s1 = "b";
            string s2 = "c";
            Console.WriteLine(s1.CompareTo(s2)<0);
            //ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(new ConfigurationOptions() { EndPoints = { {"192.168.50.100", 6379 } }});
            //IDatabase db = redis.GetDatabase();
            //db.StringSet("foo", "bar");
            //db.Get
            //Console.WriteLine(db.StringGet("foo"));
        }
    }
}
