using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace linq
{
    internal class Program
    {
        void arrayliqoperation ()
        {
            int[] data = { 10, 20,3,5,7,1,9, 70, 30, 50,10,20,30,50,40, 90, 60, 80, 70 };

            // fetch data from array
            var result = from d in data select d;
            // order by  ascending 
            var orderresult = from d in data  orderby d select d;

            //filter data grater than 50

            var greaterNumbers = from d in data where d > 50  orderby d select d;

            // order by  ascending 
            var orderResultDecending = from d in data orderby d descending select d;

            var evenNum = from d in data where (d % 2 != 0) orderby d select d;

            //remove duplicate 

            var duplicateRemove = data.Distinct().OrderBy (x=>x);

            //second highest distinct number

            var secondHighestNum = data.Distinct().OrderByDescending(x => x).Skip(1).FirstOrDefault();


            foreach (var q  in duplicateRemove)
            {
                Console.WriteLine(q);
            }


        }

        public void ListLinqOperation()
        {
            List<string> citi = new List<string>()
            { "Pune","Mumbai","Delhi","patana","Nagpur","Satara","Banglore" };

            //print each citi in cities list 
            var cities = from c in citi select c;

            //print alphabetical order

            var sequenceprint = from d in cities orderby d descending select d;

            //checkingletterstart

            var checkingletter = from r in citi where r.StartsWith("P") select r;

            //in between check letter 

            var checkchar = from c in citi where c.ToLower().Contains("a") select c;

            foreach(var c in sequenceprint)
            {
                Console.WriteLine (c);
            }
            
        }

        public void ListOfStudent()
        {
            List<student> students = new List<student>
            { 
                new student{rollNo=1,Name="Mayuri",English=67,Math=32,Science=90},
                new student{rollNo=2,Name="Mayur",English=64,Math=33,Science=40}, 
                new student{rollNo=3,Name="Mayu",English=61,Math=44,Science=50},
                new student{rollNo=4,Name="Maayu",English=56,Math=34,Science=50},
                new student{rollNo=5,Name="Sadhura",English=54,Math=24,Science=60}


            };
            //var result = students.First(x => x.Math > 50);
            //Console.WriteLine(result.Math);

            var results = students.FirstOrDefault(x => x.Math > 50);
            Console.WriteLine(results.Math);



            //var NamenEnglish = students.Select(x => new
            //{
            //    x.Name,
            //    x.English,
            //});

            // var query = from m in students where m.Name.StartsWith("S") select m;

            //var query = from s in students select s;

            //var query= from m in students where m.Math>50 select m;

            //Console.WriteLine("RollNo\tName\tMath\tEnglish\tScience");

            //foreach (var m in query)
            //{
            //    Console.WriteLine($"{m.rollNo} \t{m.Name} \t{m.English} \t{m.Math} \t{m.English}");
            //}

            //var queries = from m in students
            //              where m.Math > 50
            //              select new
            //              {
            //                  ROllNo = m.rollNo,
            //                  Name = m.Name,
            //                  English = m.English,
            //                  Math = m.Math,
            //                  Science = m.Science


            //              };
            //foreach (var q in queries)
            //{

            //    Console.WriteLine($" RollNo ={q.ROllNo}  Name={q.Name} English={q.English} MAth={q.Math} Science={q.Science}");
            //}



            //foreach(var q in query)\
            //{
            //    int totalmarks = q.English + q.Math + q.Science;
            //    float  percentage = totalmarks / 3;

            //    Console.WriteLine($"{q.rollNo} {q.Name} {q.English} {q.Math} {q.Science} {totalmarks} {percentage}");
            //}
        }

        static void Main(string[] args)
        {
            Program p= new Program();
            //p.arrayliqoperation();
            //p.ListLinqOperation();
            p.ListOfStudent();
        }
    }
}
