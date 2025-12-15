using System;
using System.Collections.Generic;
using System.Numerics;

namespace MoviManagment
{
    // Delegate TYPE (unchanged)
    public delegate void OprationSuccess(string message);

    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Actor { get; set; }
        public string Actress { get; set; }
        public int Year { get; set; }
        public string Language { get; set; }
    }

    public class MovieCollection : Dictionary<int,Movie>
    {
         

        //   delegate 
        public OprationSuccess OnSuccess;

        //Dictionary<int, Movie> movies = new Dictionary<int, Movie>();
        int counter = 0;

        public void AddMovie(string title, string actor, string actress, int year,string Language)
        {
            counter++;

            Movie m = new Movie();   
            m.Id = counter;
            m.Title = title;
            m.Actor = actor;
            m.Actress = actress;
            m.Year = year;
            m.Language = Language;

            base.Add(m.Id, m);
            OnSuccess?.Invoke("Movie Added Successfully");
        }

        // invoke delegate 
        
        

        public void Show_All_Data()
        {
            foreach (Movie movie in this.Values)
            {
                Console.Write("Id : " + movie.Id + "  ");
                Console.Write("Actor : " + movie.Actor + "  ");
                Console.Write("Actress : " + movie.Actress + "  ");
                Console.Write("Title : " + movie.Title + "  ");
                Console.Write("Year : " + movie.Year + "  ");
                Console.WriteLine();
            }
        }

        public void Remove_data_by_id(int id)
        {
            if (this.Remove(id))
            {
                OnSuccess?.Invoke("Movie Removed Successfully");
            }
            else
            {
                OnSuccess?.Invoke("Invalid id");
            }
        }

        public void Total_Movies()
        {
            Console.WriteLine("Total Movies : " + this.Count);
        }
    }

    public class MovieManager
    {
        public void Success(string message)
        {
            Console.WriteLine(message);
        }

        public static void Main(string[] args)
        {
            MovieCollection mc = new MovieCollection();

            //  subscribe delegate
            MovieManager mgr = new MovieManager();
            mc.OnSuccess = mgr.Success;
 

            while (true)
            {
                Console.WriteLine("Funtionality what you want");
                Console.WriteLine("Enter 1 For Add Movie");
                Console.WriteLine("Enter 2 For Show All Data");
                Console.WriteLine("Enter 3 For Remove Movie By Id");
                Console.WriteLine("Enter 4 For Count Total Movies");
                Console.WriteLine("----- Please Enter Right Number -----");

                int c = int.Parse(Console.ReadLine());
                

                switch (c)
                {
                    case 1:
                        
                        Console.WriteLine("Enter Movie Title ");
                          string Title = Console.ReadLine();
                        Console.WriteLine("Enter Language of Movie");
                        string Language = Console.ReadLine();
                        Console.WriteLine("Enter Movie Actor ");
                       
                          string Actor = Console.ReadLine();
                        Console.WriteLine(" Enter Movie  Actress");
                         string Actress = Console.ReadLine();

                        Console.WriteLine("Enter Movie year");
                         int Year = int.Parse(Console.ReadLine());

                        mc.AddMovie(Title,Actor,Actress,Year ,Language);
                        break;

                    case 2:
                        mc.Show_All_Data();
                        break;

                    case 3:
                        Console.WriteLine("Enter Movie Id --");
                        int id = int.Parse(Console.ReadLine());
                        mc.Remove_data_by_id(id);
                        break;

                    case 4:
                        mc.Total_Movies();
                        break;

                    default:
                        Console.WriteLine("Please Select Right Option");
                        break;
                }
            }
        }
    }
}
