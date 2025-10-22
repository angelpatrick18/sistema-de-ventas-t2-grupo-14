using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventaio___de_productos_electronicos
{
    internal class almacen_productos
    {
        // aca va el codigo d el almacen de productos aleatorio y el registrar articulos.
        

        private Productos[] articulos;
        private int contador;

        public almacen_productos(int capacidad)
        {
            articulos = new Productos[capacidad];
            contador = 0;
        }


        public void registrarArticulo(Productos articulo)//buscar articulos 
        {
            if (contador < articulos.Length)
            {
                articulos[contador] = articulo;
                contador++;
            }
            else
            {
                MessageBox.Show("Capacidad del almacén alcanzada.");
            }
        }

        public Productos[] ObtenerArticulos()
        {
            Productos[] resultados =new Productos[contador];

            for (int i = 0; i < contador; i++)
            {
                resultados[i] = articulos[i];
            }
            int n = resultados.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1; j++)
                {
                    if (resultados[j].GetHashCode() > resultados[j + 1].GetHashCode())
                    {
                        Productos productos = resultados[j];
                        Productos temp = productos;


                        resultados[j] = resultados[j + 1];
                        resultados[j + 1] = temp;
                    }
                }
            }
            return resultados;
        }
        // falta probar si funciona y enlazar con el form y el botos aleatorio
        //
        public Random G14_random { get; private set; }

        private List<string> G14_nombres;
        private List<string> G14_marcas;
        private List<string> G14_categorias;
        public Productos[] GetArticulos()
        {
            
        
        

            G14_random = new Random();

            G14_nombres = new List<string> { "Laptop", "Smartphone", "Tablet", "Monitor", "Mouse", "Teclado", "Auriculares", "Impresora", "Cámara", "Smartwatch" };
            G14_marcas = new List<string> { "Samsung", "Apple", "Lenovo", "HP", "Sony", "Logitech", "Acer", "Dell", "Xiaomi", "Asus" };
            G14_categorias = new List<string> { "Computadoras", "Periféricos", "Audio", "Video", "Accesorios" };

            Random rand = new Random();

            for (int i = 0; i < articulos.Length; i++)
            {
                string nombre = G14_nombres[rand.Next(G14_nombres.Count)];
                string marca = G14_marcas[rand.Next(G14_marcas.Count)];
                string categoria = G14_categorias[rand.Next(G14_categorias.Count)];
                double precio = Math.Round(rand.NextDouble() * 1000 + 50, 2); // Precio entre 50 y 1050
                int cantidad = rand.Next(1, 100); // Cantidad entre 1 y 100
                articulos[i] = new Productos(nombre, marca, categoria, precio, cantidad);

            }
            return articulos;
        }
    }
}      
      