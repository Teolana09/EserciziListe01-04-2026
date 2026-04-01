namespace EserciziListe01_04_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Progetto Liste 01/04/2026");
            List<int> numeri = new List<int>();
            for (int i = 1;i <= 10; i++)
            {
                numeri.Add(i);
                
            }
            foreach (int k in numeri)
            {
                Console.Write($"[{k}]");
            }
            
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();
            List<int> numeri2 = new List<int>() { 1,2,3,4,5};
            int somma = 0;
            foreach(int i in numeri2)
            {
                 somma += i;

            }        
            
            Console.WriteLine(somma);
            
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();
            List<int> numeri3 = new List<int>() { 1, 2, 3, 4, 5 };
            foreach(int i in numeri3)
            {
                if (i % 2 == 0)
                {
                    List<int> pari = new List<int>() {i};
                    foreach (int k in pari)
                    {
                        Console.WriteLine(i);
                    }
                }               

            }
            
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();
            List<string> numeri4 = new List<string>() {"a", "b", "c", "c", "b", "s"};
            List<string> numeri42 = new List<string>();
            foreach (string s in numeri4)
            {
                bool duplicato = numeri42.Contains(s);
                if (duplicato != true)
                {
                    numeri42.Add(s);
                }
                
            }
            foreach (string s in numeri42)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();
            List<int> numeri5 = new List<int>() { 1, 2, 3, 4, 5 };
            Console.WriteLine("inserisci il numero che vuoi eliminare");
            int n = Convert.ToInt32(Console.ReadLine());                                  
            int n2 = numeri5.IndexOf(n);
            if(n2 != -1)
            {

                numeri5.Remove(n);
                
            }
            else
            {
                Console.WriteLine("il numero non è presente");
                
            }
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();
            List<int> numeri6 = new List<int>() { 1, 2, 3, 4, 5 };
            List<int> numeri62= new List<int>() { 1, 6, 3, 7, 5 };
            List<int> numeri63 = new List<int>();
            for(int i =0;  i<numeri6.Count; i++)
            {
                if (numeri6[i] == numeri62[i])
                {
                    numeri63.Add(numeri62[i]);
                }
            }
            foreach (int i in numeri63)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();






        }
           
    }
}
