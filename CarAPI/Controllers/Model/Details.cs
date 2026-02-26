namespace CarApi.Controllers.Model
{
    public class Details
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public void Repair()
        {
            Console.WriteLine("Repaired");
        }

    }
}
