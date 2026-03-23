using System;

ArbolBinarioBusqueda bst = new ArbolBinarioBusqueda();
string opcion;

do
{
    Console.WriteLine("\n--- MENÚ BST ---");
    Console.WriteLine("1. Insertar  2. Buscar  3. Eliminar  4. Recorridos  5. Estadísticas  6. Limpiar  0. Salir");
    Console.Write("Seleccione: ");
    opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Valor a insertar: ");
            if (int.TryParse(Console.ReadLine(), out int v1)) bst.Insertar(v1);
            break;
        case "2":
            Console.Write("Buscar valor: ");
            if (int.TryParse(Console.ReadLine(), out int v2))
                Console.WriteLine(bst.Buscar(v2) ? "¡Encontrado!" : "No existe.");
            break;
        case "3":
            Console.Write("Eliminar valor: ");
            if (int.TryParse(Console.ReadLine(), out int v3)) bst.Eliminar(v3);
            break;
        case "4":
            if (bst.Raiz == null) Console.WriteLine("El árbol está vacío.");
            else {
                Console.Write("\nInorden: "); bst.Inorden(bst.Raiz);
                Console.Write("\nPreorden: "); bst.Preorden(bst.Raiz);
                Console.Write("\nPostorden: "); bst.Postorden(bst.Raiz);
                Console.WriteLine();
            }
            break;
        case "5":
            if (bst.Raiz != null) {
                Console.WriteLine($"Mínimo: {bst.ValorMinimo(bst.Raiz)}");
                Console.WriteLine($"Máximo: {bst.ValorMaximo(bst.Raiz)}");
                Console.WriteLine($"Altura: {bst.ObtenerAltura(bst.Raiz)}");
            } else Console.WriteLine("Árbol vacío");
            break;
        case "6":
            bst.Raiz = null;
            Console.WriteLine("Árbol limpiado con éxito.");
            break;
    }
} while (opcion != "0");



public class Nodo
{
    public int Valor;
    public Nodo Izquierdo, Derecho;
    public Nodo(int item) { Valor = item; Izquierdo = Derecho = null; }
}

public class ArbolBinarioBusqueda
{
    public Nodo Raiz;

    public void Insertar(int valor) => Raiz = InsertarRecursivo(Raiz, valor);
    private Nodo InsertarRecursivo(Nodo raiz, int valor)
    {
        if (raiz == null) return new Nodo(valor);
        if (valor < raiz.Valor) raiz.Izquierdo = InsertarRecursivo(raiz.Izquierdo, valor);
        else if (valor > raiz.Valor) raiz.Derecho = InsertarRecursivo(raiz.Derecho, valor);
        return raiz;
    }

    public bool Buscar(int valor) => BuscarRecursivo(Raiz, valor);
    private bool BuscarRecursivo(Nodo raiz, int valor)
    {
        if (raiz == null) return false;
        if (raiz.Valor == valor) return true;
        return valor < raiz.Valor ? BuscarRecursivo(raiz.Izquierdo, valor) : BuscarRecursivo(raiz.Derecho, valor);
    }

    public void Eliminar(int valor) => Raiz = EliminarRecursivo(Raiz, valor);
    private Nodo EliminarRecursivo(Nodo raiz, int valor)
    {
        if (raiz == null) return raiz;
        if (valor < raiz.Valor) raiz.Izquierdo = EliminarRecursivo(raiz.Izquierdo, valor);
        else if (valor > raiz.Valor) raiz.Derecho = EliminarRecursivo(raiz.Derecho, valor);
        else {
            if (raiz.Izquierdo == null) return raiz.Derecho;
            if (raiz.Derecho == null) return raiz.Izquierdo;
            raiz.Valor = ValorMinimo(raiz.Derecho);
            raiz.Derecho = EliminarRecursivo(raiz.Derecho, raiz.Valor);
        }
        return raiz;
    }

    public int ValorMinimo(Nodo raiz) {
        int min = raiz.Valor;
        while (raiz.Izquierdo != null) { min = raiz.Izquierdo.Valor; raiz = raiz.Izquierdo; }
        return min;
    }

    public int ValorMaximo(Nodo raiz) {
        int max = raiz.Valor;
        while (raiz.Derecho != null) { max = raiz.Derecho.Valor; raiz = raiz.Derecho; }
        return max;
    }

    public int ObtenerAltura(Nodo raiz) => raiz == null ? 0 : 1 + Math.Max(ObtenerAltura(raiz.Izquierdo), ObtenerAltura(raiz.Derecho));

    public void Inorden(Nodo raiz) { if (raiz != null) { Inorden(raiz.Izquierdo); Console.Write(raiz.Valor + " "); Inorden(raiz.Derecho); } }
    public void Preorden(Nodo raiz) { if (raiz != null) { Console.Write(raiz.Valor + " "); Preorden(raiz.Izquierdo); Preorden(raiz.Derecho); } }
    public void Postorden(Nodo raiz) { if (raiz != null) { Postorden(raiz.Izquierdo); Postorden(raiz.Derecho); Console.Write(raiz.Valor + " "); } }
}