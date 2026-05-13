namespace ParProg1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Andreas andreas = new Andreas();
            andreas.introduksjon();
            andreas.hobby();
            andreas.utførHobby();
            andreas.gethobby();

            Hans hans = new Hans();
            hans.introduksjon();
            hans.hobby();
            hans.utførHobby();
            hans.gethobby();
            var person = new Person("John", 30, "reading");
            person.Introduce();
            Console.ReadKey();
        }
    }
    class Andreas
    {
        private string navn = "Andreas";
        private int alder = 27;
        private string hårfarge = "mørkeblondt";
        public List<string> Hobbyer2 = ["gaming", "film", "koding"];

        public void introduksjon()
        {
            Console.WriteLine($"Jeg heter {navn}, jeg er {alder} år og har {hårfarge} hår");
        }

        public void hobby()
        {
            Console.WriteLine($"Jeg liker {string.Join(", ", Hobbyer2)}");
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
