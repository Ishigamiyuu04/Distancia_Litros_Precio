using System;
using System.Collections.Generic;
using System.Text;

namespace Distancia_Litros_Precio.Models
{
    internal class Vehiculo
    {
        public double distanciaRecorrida { get; set; }//km mayor a 0
        public double litrosConsumidos { get; set; }//L mayor a 0
        public double precioPorLitro { get; set; }//$/L mayor a 0

        public double CalcularRendimiento() => distanciaRecorrida / litrosConsumidos;

        public double CalcularCosto() => litrosConsumidos * precioPorLitro;

        public string CategoriaRendimiento()
        {
            double rendimiento = CalcularRendimiento();
            if (rendimiento < 8)
            {
                return "Bajo";
            }
            else if (rendimiento >= 8 && rendimiento < 12)
            {
                return "Moderado";
            }
            else if(rendimiento >= 12 && rendimiento < 16)
            {
                return "Bueno";
            }
            else
            {
                return "Alto";
            }
        }


    }
}
