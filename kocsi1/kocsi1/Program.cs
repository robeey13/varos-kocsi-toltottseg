namespace kocsi1
{



    internal class Program
    {
        static void Main(string[] args)
        {


            try
            {
                StreamReader sr = new StreamReader("adatok.csv");

                string lineHead = sr.ReadLine();

                string line;

                while ((line = sr.ReadLine()) != null )
                {
      
                    

                }

                sr.Close();


            }
            catch (Exception e)
            {
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
            }


        }
    }
}
