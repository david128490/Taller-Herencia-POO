namespace GeometricFigures.Backend
{
    public class Parallelogram : Rectangle
    {
        private double _h;

        public double H
        {
            get => _h;
            set
            {
                ValidateH(value);
                _h = value;
            }
        }

        public Parallelogram(
            string name,
            double a,
            double b,
            double h)
            : base(name, a, b)
        {
            H = h;
        }

        private void ValidateH(double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("La altura debe ser mayor que cero.");
            }
        }

        public override double GetArea()
        {
            return B * H;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
    }
}