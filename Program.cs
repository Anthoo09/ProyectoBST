using System;

class Program
{
    static void Main()
    {
        ArbolBST arbol = new ArbolBST();
        int opcion = -1;

        while (opcion != 0)
        {
            Console.WriteLine("\n--- MENU BST ---");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorridos");
            Console.WriteLine("5. Minimo y Maximo");
            Console.WriteLine("6. Altura");
            Console.WriteLine("7. Limpiar");
            Console.WriteLine("0. Salir");

            Console.Write("Opcion: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Console.Write("Ingrese valor: ");
                int valor = int.Parse(Console.ReadLine());
                arbol.Raiz = arbol.Insertar(arbol.Raiz, valor);
            }
            else if (opcion == 2)
            {
                Console.Write("Buscar valor: ");
                int valor = int.Parse(Console.ReadLine());
                Console.WriteLine(arbol.Buscar(arbol.Raiz, valor) ? "Encontrado" : "No encontrado");
            }
            else if (opcion == 3)
            {
                Console.Write("Eliminar valor: ");
                int valor = int.Parse(Console.ReadLine());
                arbol.Raiz = arbol.Eliminar(arbol.Raiz, valor);
            }
            else if (opcion == 4)
            {
                Console.WriteLine("InOrden:");
                arbol.InOrden(arbol.Raiz);
                Console.WriteLine("\nPreOrden:");
                arbol.PreOrden(arbol.Raiz);
                Console.WriteLine("\nPostOrden:");
                arbol.PostOrden(arbol.Raiz);
            }
            else if (opcion == 5)
            {
                Console.WriteLine("Min: " + arbol.Minimo(arbol.Raiz));
                Console.WriteLine("Max: " + arbol.Maximo(arbol.Raiz));
            }
            else if (opcion == 6)
            {
                Console.WriteLine("Altura: " + arbol.Altura(arbol.Raiz));
            }
            else if (opcion == 7)
            {
                arbol.Limpiar();
                Console.WriteLine("Arbol limpio");
            }
        }
    }
}