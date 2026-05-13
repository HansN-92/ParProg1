namespace ParProg1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hans hans = new Hans();
            hans.introduksjon();
            hans.hobby();
            hans.utførHobby();
            hans.gethobby();
        }
    }

    class Hans
    {
        private string navn = "Hans";
        private int alder = 34;
        private string hårfarge = "mørkeblondt";
        public List<string> Hobbyer = ["gaming", "film", "koding"];

        public void introduksjon()
        {
            Console.WriteLine($"Jeg heter {navn}, jeg er {alder} år og har {hårfarge} hår");
        }

        public void hobby()
        {
            Console.WriteLine($"Jeg liker {string.Join(", ", Hobbyer)}");
        }

        public void utførHobby()
        {
            Console.Write("Nå gjør jeg ");
        }

        public void gethobby()
        {
            Random rand = new Random();
            var list = new List<string> { "gaming", "film", "koding" };

            int index = rand.Next(list.Count);
            string randomString = list[index];
            Console.WriteLine(randomString);

            // for (int i = 0; i < Hobbyer.Count; i++)
            // {
            //     string currentHobby = Hobbyer[i];
            //     Console.WriteLine(currentHobby);
            // }

        }
    }
}
