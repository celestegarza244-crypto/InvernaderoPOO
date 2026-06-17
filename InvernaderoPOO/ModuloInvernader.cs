using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvernaderoPOO
{
    public class ModuloInvernadero
    {
        public string Nombre { get; set; }
        public double Temperatura { get; set; }
        public double Humedad { get; set; }
        public double Luz { get; set; }
        public ModuloInvernadero(string nombre, double temperatura, double humedad, double luz)
        {
            Nombre = nombre;
            Temperatura = temperatura;
            Humedad = humedad;
            Luz = luz;
        }
        public string Estado
        {
            get
            {
                if (Temperatura < 10 || Temperatura > 35 || Humedad < 30 || Humedad > 80 || Luz < 20 || Luz > 90)
                    return "ALERTA";
                return "OK";
            }
        }
    }
}
