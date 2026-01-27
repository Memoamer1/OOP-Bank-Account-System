using System;
namespace learing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            rectangle rect = new rectangle();
            rect.set_length(5);
            rect.set_width(4);
            Console.WriteLine("Area of Rectangle: " + rect.calculateArea());
            Console.WriteLine("_____________________");
            circle circ = new circle();
            circ.set_radius(3);
            Console.WriteLine("Area of Circle: " + circ.calculateArea());
        }
    }
    //interface
   public interface Ishape 
    {
        double calculateArea();

    }
    public interface Icolor
    {
        string get_color();
    }
    public interface Icolorfulshape : Ishape , Icolor
    {

    }
    public abstract class shape
    {
        public abstract double calculateArea();
        //method with implementation
        public void getname()
        {
            Console.WriteLine("This is a shape");
        }

    }
    public class rectangle : Ishape , Icolor
    {
        public double length;
        public double width;
        public rectangle()
        {
            length = 0;
            width = 0;
        }
        public rectangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }
        public double get_length()
        {
            return length;
        }
        public double get_width()
        {
            return width;
        }
        public void set_length( double length)
        {
            this.length = length;
        }
        public void set_width(double width)
        {
            this.width = width;
        }
        public double calculateArea()
        {
            return length * width;
        }

        public string get_color()
        {
            return "red";
        }
    }
    public class circle : Ishape
    {
        public double radius;

        public circle()
        {
            radius = 0;
        }
        public circle(double radius)
        {
            this.radius = radius;
        }
        public double get_radius()
        {
            return radius;
        }
        public void set_radius(double radius)
        {
            this.radius = radius;
        }
        public double calculateArea()
        {
            return Math.PI * radius * radius;
        }
    }

}
