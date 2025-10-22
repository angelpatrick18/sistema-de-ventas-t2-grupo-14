namespace inventaio___de_productos_electronicos
{
    internal class Productos
    {
        private string nombre;
        private string marca;
        private string categoria;
        private double precio;
        private int cantidad;

        public Productos(int contador)
        {
        }

        public Productos(string nombre, string marca, string categoria, double precio, int cantidad)
        {
            this.nombre = nombre;
            this.marca = marca;
            this.categoria = categoria;
            this.precio = precio;
            this.cantidad = cantidad;
        }
    }
}