using System;

class CalculadoraSimpleConsola
{
    static void Main(String[] args)
    {

        Console.WriteLine("Calculadora basica en c# en consola");

        while(true)
        {
            Console.WriteLine("Escribe salir o exit en cualquier momento para salir\n");
            
            if(!TryNum("Introduce el primer número: ", out double num1, out bool salir) || salir) break;

            if(!TryOpe("Introduce la operacion (+,-,*,/): ", out string ope, out salir) || salir) break;

            if(!TryNum("Introduce el segundo número: ", out double num2, out salir) || salir) break;

            switch(ope)
            {
                case "+":
                    Console.WriteLine("El resultado es: "+ Sumar(num1, num2)+ "\n");
                    break;
                case "-":
                    Console.WriteLine("El resultado es: "+ Restar(num1, num2)+ "\n");
                    break;
                case "*":
                    Console.WriteLine("El resultado es: "+ Multiplicar(num1, num2)+ "\n");
                    break;
                case "/":
                    Console.WriteLine("El resultado es: "+ Dividir(num1, num2) + "\n");
                    break;
                default:
                    Console.WriteLine("Pon una de las operaciones.\n");
                    break;
            }
        }
    }

    static bool Salir(string? s){
        return string.Equals(s?.Trim(), "salir", StringComparison.OrdinalIgnoreCase) || 
        string.Equals(s?.Trim(), "exit", StringComparison.OrdinalIgnoreCase);
    }

    static bool TryNum(string? s, out double num, out bool salir)
    {
        salir = false;
        num=0;

        while (true)
        {
            Console.Write(s);
            
            string? input = Console.ReadLine();

            if (Salir(input))
            {
                salir = true;
                return false;
            }

            if (double.TryParse(input, out num))
                return true;
            
            Console.WriteLine("No has puesto ningun número");
        }
    }

    static bool TryOpe(string? s, out string ope, out bool salir)
    {
        salir = false;
        ope = "";

        while (true)
        {
            Console.Write(s);
            
            string? input = Console.ReadLine();

            if (Salir(input))
            {
                salir = true;
                return false;
            }

            if (input?.Trim()== "+" || input?.Trim()== "-" || input?.Trim()== "*" || input?.Trim()== "/")
            {
                ope = input.Trim();
                return true;
            }
            Console.WriteLine("Debes poner un simbolo de operación.");
        }
    }

    static double Sumar(double num1, double num2) => num1+num2;

    static double Restar(double num1, double num2) => num1-num2;

    static double Multiplicar(double num1, double num2) => num1*num2;

    static double Dividir(double num1, double num2){
        if(num2==0)
        {
            Console.WriteLine("No se puede dividir entre 0");
            return 0;
        }
        return num1/num2;
    }
}

