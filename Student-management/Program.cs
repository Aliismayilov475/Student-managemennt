using System;

namespace StudentManagement
{
    class Student
    {
        public int Id;
        public string Name;
        public string Surname;
        public int[] Grades;

        public Student(int id, string name, string surname)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Grades = new int[0];
        }

        // Orta qiyməti hesablayan metod
        public double GetAverage()
        {
            if (Grades.Length == 0)
                return 0;

            int cem = 0;
            for (int i = 0; i < Grades.Length; i++)
            {
                cem += Grades[i];
            }
            return (double)cem / Grades.Length;
        }

        // Telebenin melumatlarını gösderen metod
        public void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}, Ad: {Name}, Soyad: {Surname}, Orta bal: {GetAverage():0.00}");
        }
    }

    class Program
    {
        static Student[] students = new Student[0];

        static void Main()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- TELEBE SISTEMI ---");
                Console.WriteLine("1. Telebe elave et");
                Console.WriteLine("2. Telebeni sil");
                Console.WriteLine("3. Qiymet elave et");
                Console.WriteLine("4. Telebeleri goster");
                Console.WriteLine("5. Cixis");
                Console.Write("Secim: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        RemoveStudent();
                        break;
                    case "3":
                        AddGrade();
                        break;
                    case "4":
                        ShowStudents();
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine(" Proqram bitdi.");
                        break;
                    default:
                        Console.WriteLine(" Yanlış seçim etdiniz!");
                        break;
                }
            }
        }

        static void AddStudent()
        {
            Console.Write("\nID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ad: ");
            string ad = Console.ReadLine();
            Console.Write("Soyad: ");
            string soyad = Console.ReadLine();

            Student yeni = new Student(id, ad, soyad);

            // Array olcusu boyudulur
            Student[] temp = new Student[students.Length + 1];
            for (int i = 0; i < students.Length; i++)
            {
                temp[i] = students[i];
            }
            temp[temp.Length - 1] = yeni;
            students = temp;

            Console.WriteLine(" Telebe elave olundu.");
        }

        static void RemoveStudent()
        {
            Console.Write("\nSilinecek telebenin IDsi: ");
            int id = Convert.ToInt32(Console.ReadLine());

            int index = -1;
            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine(" Bele telebe yoxdur.");
                return;
            }

            // Yeni array yaradırıq və tələbəni çıxarırıq
            Student[] temp = new Student[students.Length - 1];
            int say = 0;
            for (int i = 0; i < students.Length; i++)
            {
                if (i == index)
                    continue;
                temp[say] = students[i];
                say++;
            }
            students = temp;

            Console.WriteLine(" Telebe silindi");
        }

        static void AddGrade()
        {
            Console.Write("\nTelebenin ID-si: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student secilmis = null;
            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Id == id)
                {
                    secilmis = students[i];
                    break;
                }
            }

            if (secilmis == null)
            {
                Console.WriteLine(" Telebe tapilmadi.");
                return;
            }

            Console.Write("Yeni qiymet: ");
            int qiymet = Convert.ToInt32(Console.ReadLine());

            // Kohne qiymetleri yeni arraye kopyalayırıq
            int[] yeniGrades = new int[secilmis.Grades.Length + 1];
            for (int i = 0; i < secilmis.Grades.Length; i++)
            {
                yeniGrades[i] = secilmis.Grades[i];
            }
            yeniGrades[yeniGrades.Length - 1] = qiymet;
            secilmis.Grades = yeniGrades;

            Console.WriteLine(" Qiymet elave olundu.");
        }

        static void ShowStudents()
        {
            if (students.Length == 0)
            {
                Console.WriteLine(" Hec bir telebe yoxdu ");
                return;
            }

            Console.WriteLine("\n------------");
            for (int i = 0; i < students.Length; i++)
            {
                students[i].ShowInfo();
            }
        }
    }
}

