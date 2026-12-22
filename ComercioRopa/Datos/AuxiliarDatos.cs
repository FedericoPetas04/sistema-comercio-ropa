using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ComercioRopa.Entidades;

namespace ComercioRopa.Datos
{
    /// <summary>Tablas auxiliares: el mismo código sirve para las 4.</summary>
    public static class AuxiliarDatos
    {
        // ---------- Condiciones IVA (tabla fija) ----------

        /// <summary>Condiciones IVA (solo lectura).</summary>
        public static DataTable CondicionesIva()
        {
            return Conexion.EjecutarTabla("spu_mostrarCondicionesIva");
        }

        // ---------- Nombres según la tabla ----------

        // Singular: spu_alta / spu_update / spu_baja
        private static string Entidad(TablaAuxiliar tabla)
        {
            switch (tabla)
            {
                case TablaAuxiliar.Categorias: return "Categoria";
                case TablaAuxiliar.Talles: return "Talle";
                case TablaAuxiliar.Colores: return "Color";
                case TablaAuxiliar.MetodosPago: return "MetodoPago";
                default: throw new ArgumentOutOfRangeException(nameof(tabla));
            }
        }

        // Plural: spu_mostrar
        private static string Plural(TablaAuxiliar tabla)
        {
            switch (tabla)
            {
                case TablaAuxiliar.Categorias: return "Categorias";
                case TablaAuxiliar.Talles: return "Talles";
                case TablaAuxiliar.Colores: return "Colores";
                case TablaAuxiliar.MetodosPago: return "MetodosPago";
                default: throw new ArgumentOutOfRangeException(nameof(tabla));
            }
        }

        /// <summary>Columna id (id_talle, id_color...).</summary>
        public static string ColumnaId(TablaAuxiliar tabla)
        {
            switch (tabla)
            {
                case TablaAuxiliar.Categorias: return "id_categoria";
                case TablaAuxiliar.Talles: return "id_talle";
                case TablaAuxiliar.Colores: return "id_color";
                case TablaAuxiliar.MetodosPago: return "id_metodo_pago";
                default: throw new ArgumentOutOfRangeException(nameof(tabla));
            }
        }

        // ---------- ABM genérico ----------

        /// <summary>Lista la tabla (grilla o combos).</summary>
        public static DataTable Listar(TablaAuxiliar tabla, bool soloActivos)
        {
            return Conexion.EjecutarTabla("spu_mostrar" + Plural(tabla),
                Conexion.P("@solo_activos", soloActivos));
        }

        /// <summary>Alta. Devuelve el id nuevo. "orden" solo en Talles.</summary>
        public static int Alta(TablaAuxiliar tabla, string descripcion, short orden)
        {
            // Salida: el id nuevo
            SqlParameter pId = new SqlParameter("@" + ColumnaId(tabla), SqlDbType.Int) { Direction = ParameterDirection.Output };

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(Conexion.P("@descripcion", descripcion));
            if (tabla == TablaAuxiliar.Talles)
                parametros.Add(Conexion.P("@orden", orden));
            parametros.Add(pId);

            Conexion.EjecutarNoQuery("spu_alta" + Entidad(tabla), parametros.ToArray());
            return (int)pId.Value;
        }

        /// <summary>Modifica ("orden" solo en Talles).</summary>
        public static void Modificar(TablaAuxiliar tabla, int id, string descripcion, short orden, bool activo)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(Conexion.P("@" + ColumnaId(tabla), id));
            parametros.Add(Conexion.P("@descripcion", descripcion));
            if (tabla == TablaAuxiliar.Talles)
                parametros.Add(Conexion.P("@orden", orden));
            parametros.Add(Conexion.P("@activo", activo));

            Conexion.EjecutarNoQuery("spu_update" + Entidad(tabla), parametros.ToArray());
        }

        /// <summary>Baja lógica (activo = 0).</summary>
        public static void Baja(TablaAuxiliar tabla, int id)
        {
            Conexion.EjecutarNoQuery("spu_baja" + Entidad(tabla),
                Conexion.P("@" + ColumnaId(tabla), id));
        }
    }
}
