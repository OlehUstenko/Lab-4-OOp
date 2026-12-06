using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace Lab_4_OOp
{
    internal class PolarCoordinates : IMyNumber<PolarCoordinates>
    {
        public double Radius { get; }
        public double Angle { get; } // у радіанах

        // Основний конструктор (кут у радіанах)
        public PolarCoordinates(double radius, double angleInRadians)
        {
            // Якщо радіус від'ємний, робимо його додатним і розвертаємо кут на 180°
            if (radius < 0)
            {
                Radius = -radius;
                Angle = NormalizeAngle(angleInRadians + Math.PI);
            }
            else
            {
                Radius = radius;
                Angle = NormalizeAngle(angleInRadians);
            }
        }

        // Допоміжний фабричний метод, якщо зручніше задавати кут у градусах
        public static PolarCoordinates FromDegrees(double radius, double angleInDegrees)
        {
            double radians = angleInDegrees * Math.PI / 180.0;
            return new PolarCoordinates(radius, radians);
        }

        // Додавання (через пряму полярну формулу)
        public PolarCoordinates Add(PolarCoordinates b)
        {
            if (b == null) throw new ArgumentNullException(nameof(b));

            double deltaAngle = b.Angle - this.Angle;
            double newRadius = Math.Sqrt(
                this.Radius * this.Radius +
                b.Radius * b.Radius +
                2 * this.Radius * b.Radius * Math.Cos(deltaAngle)
            );

            double newAngle = this.Angle + Math.Atan2(
                b.Radius * Math.Sin(deltaAngle),
                this.Radius + b.Radius * Math.Cos(deltaAngle)
            );

            return new PolarCoordinates(newRadius, newAngle);
        }

        // Віднімання через пряму полярну формулу
        public PolarCoordinates Subtract(PolarCoordinates b)
        {
            if (b == null) throw new ArgumentNullException(nameof(b));

            double deltaAngle = b.Angle - this.Angle;
            double newRadius = Math.Sqrt(
                this.Radius * this.Radius +
                b.Radius * b.Radius -
                2 * this.Radius * b.Radius * Math.Cos(deltaAngle)
            );

            double newAngle = this.Angle + Math.Atan2(
                -b.Radius * Math.Sin(deltaAngle),
                this.Radius - b.Radius * Math.Cos(deltaAngle)
            );

            return new PolarCoordinates(newRadius, newAngle);
        }

        // Множення: радіуси множаться, кути додаються
        public PolarCoordinates Multiply(PolarCoordinates b)
        {
            if (b == null) throw new ArgumentNullException(nameof(b));

            return new PolarCoordinates(
                this.Radius * b.Radius,
                this.Angle + b.Angle
            );
        }

        // Ділення: радіуси діляться, кути віднімаються
        public PolarCoordinates Divide(PolarCoordinates b)
        {
            if (b == null) throw new ArgumentNullException(nameof(b));
            if (b.Radius == 0) throw new DivideByZeroException("Неможливо поділити на полярну координату з нульовим радіусом.");

            return new PolarCoordinates(
                this.Radius / b.Radius,
                this.Angle - b.Angle
            );
        }

        // щоб кут завжди залишався в межах [0, 2π)
        private static double NormalizeAngle(double angle)
        {
            double twoPi = 2 * Math.PI;
            angle %= twoPi;
            if (angle < 0) angle += twoPi;
            return angle;
        }

        public override string ToString()
        {
            double degrees = Angle * 180.0 / Math.PI;
            return $"(r = {Radius:F2}; φ = {Angle:F2} рад / {degrees:F1}°)";
        }
    }
}
