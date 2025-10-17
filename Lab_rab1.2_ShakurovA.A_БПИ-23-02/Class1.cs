using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab1._2_ShakurovA.A_БПИ_23_02
{
    abstract class Function
    {
        public abstract string Name { get; }   
        public abstract double Value(double x);
        public abstract Function Derivative();
    }

    class ArctanFunction : Function
    {
        public override string Name =>"arctan(x)";
        public override double Value(double x) => Math.Atan(x);
        public override Function Derivative() => new RationalFunction(1,1,0,2);
    }

    class ArccotFunction : Function
    {
        public override string Name => "arccot(x)";
        public override double Value(double x) => Math.PI/2 - Math.Atan(x);
        public override Function Derivative() => new RationalFunction(-1,1,0,2);
    }

    class RationalFunction : Function
    {
        private readonly double numerator;
        private readonly double denominatorConst;
        private readonly double coefficient;
        private readonly int power;

        public RationalFunction(double num, double coeff, double c, int pow)
        {
            numerator = num;
            coefficient = coeff;
            power = pow;
            denominatorConst = c;
        }

        public override string Name => $"{numerator}/({coefficient}*x^{power} + {denominatorConst})";
        public override double Value(double x)
        {
            return numerator / (coefficient * Math.Pow(x, power) + denominatorConst);
        }

        public override Function Derivative()
        {
            throw new NotImplementedException();
        }
    }
}
