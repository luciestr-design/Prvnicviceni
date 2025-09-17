namespace Prvnicviceni
{
    internal class Program
    {
       // alt gr + b nebo n
        static void Main(string[] args)
        {
            int a = 5;
            int b = 2;
            
            double vysledek = Math.Pow(a, b);
            Console.WriteLine("Hello, World!");
            // levý alt + num94
            Console.WriteLine($"Mocnina {a} na {b} = {vysledek}");

            string jmeno = "honza";
            Console.WriteLine(jmeno);

            /*                                0        1          2         3    */
            var list = new List<string>() { "Pepa", "Karel", "Mirek", "Kryštof" };

            Console.WriteLine($"Seznam jmen: {string.Join(",", list)}");
            Console.WriteLine($"Jméno na pozici 3 = {list[3]}");

          //string jmena = $"Seznam jmen: {string.Join(",", list)}";

            list.Add("Jirka");

            string jmena = $"Seznam jmen: {string.Join(",", list)}";

            Console.WriteLine(jmena);

            list.RemoveAt(0);
            jmena = $"Seznam jmen: {string.Join(",", list)}";
            Console.WriteLine(jmena);

            list.Remove("Karel");
            jmena = $"Seznam jmen: {string.Join(",", list)}";
            Console.WriteLine(jmena);

            var s1 = new Student("Jan", "Novák", 20);
            var s2 = new Student("Petr", "Svoboda", 22);
            var s3 = new Student("Karel", "Dvořák", 19);
            var s4 = new Student("Mirek", "Černý", 21);

            Console.WriteLine(s1.jmeno);
            Console.WriteLine(s2.jmeno);
            Console.WriteLine(s1.prijmeni);

            var liststud = new List<Student>() {  };

            liststud.Add(s1);
            liststud.Add(s2);
            liststud.Add(s3);
            liststud.Add(s4);   

            foreach (var student in liststud)
            {
                Console.WriteLine($"Student: {student.jmeno} {student.prijmeni}, věk: {student.vek}");
            }

            var SeznamStudentu = new List<Student>()
            {
                new Student("Jan", "Lukavský", 23),
                new Student("Petr", "Novotný", 21),
                new Student("Karel", "Svoboda", 22),
                new Student("Mirek", "Dvořák", 20),
                new Student("Anna", "Malá", 18),
                new Student("Eva", "Černá", 19)

            };

            foreach (var student in SeznamStudentu) 
            {
                Console.WriteLine($"Student: {student.jmeno}");
            }

            Console.WriteLine(s1.Popis());
        }

    }

    public class Student

    {
        //Prázdný konstruktor
        /*public Student () { }
         */
        public Student() { }

        public string jmeno;
        public string prijmeni;
        public int vek;

        public Student (string Jmeno, string Prijmeni, int Vek)
        {
            this.jmeno = Jmeno;
            this.prijmeni = Prijmeni;
            this.vek = Vek;
        }

       public string Popis()
        {
            return $"Student: {jmeno} {prijmeni}, věk: {vek}";   
        }

        public string JinyZapisPopis() => $"Student: {jmeno} {prijmeni}, věk: {vek}";
    }
}
