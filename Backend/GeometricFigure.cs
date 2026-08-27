namespace GeometricFigures.Backend
{
    public abstract class GeometricFigure
    {
        public string Name { get; set; }

        protected GeometricFigure(string name)
        {
            Name = name;
        }

        public abstract double GetArea();

        public abstract double GetPerimeter();

        public override string ToString()
        {
            return $"{Name,-12} => Area.....: {GetArea(),12:F5}    Perimeter: {GetPerimeter(),12:F5}";
        }
    }
}