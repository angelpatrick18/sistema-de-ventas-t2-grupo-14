using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventaio___de_productos_electronicos
{
    public class Lista_productos
    {
        public string G14_Nombre { get; set; }

        public int G14_Cantidad { get; set; }

        public double G14_Precio { get; set; }


        public Lista_productos(string g14_Nombre, int g14_Cantidad, double g14_Precio)
        {
            G14_Nombre = g14_Nombre;
            G14_Cantidad = g14_Cantidad;
            G14_Precio = g14_Precio;
        }
    }
}
