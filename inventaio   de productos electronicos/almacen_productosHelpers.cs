using System.Collections.Generic;

namespace inventaio___de_productos_electronicos
{
    internal static class almacen_productosHelpers
    {

        // Método de acceso para usar las categorías en otros formularios
        public static List<Categoria> ObtenerCategorias()
        {
            return GetG14_ListaCategorias1();
        }
    }
}