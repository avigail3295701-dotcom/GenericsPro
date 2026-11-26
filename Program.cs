namespace GenericsPro
{
    internal class Program
    {
        public static void Con<T>(T obj)
        {
            string[] arr = { "תפוח", "מלון", "אגס", "אפרסק" };

            Console.WriteLine(string.Join(",", arr));
        }
        static void Main(string[] args)
        {
            ClassObjcs<string> k = new ClassObjcs<string>("Shabat shalom");
            Con(k.GetObj());

            int[] arr = { 1, 2, 3, 4, 5 };
            SwopArr<int> index = new SwopArr<int>(arr);
            
            index.Swap(0, 4);
            Console.WriteLine(string.Join(",", arr));

            string[] names = { "Avi", "Dani", "Shoshi", "Rut", "Sari"};
            SwopArr<string> name = new SwopArr<string>(names);

            name.Swap(0, 4);
            Console.WriteLine(string.Join(",", names));
        }
    }
}
