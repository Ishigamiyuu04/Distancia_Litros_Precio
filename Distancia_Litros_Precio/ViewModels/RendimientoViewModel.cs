using System;
using System.Collections.Generic;
using System.Text;
using Distancia_Litros_Precio.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Distancia_Litros_Precio.ViewModels
{
    public class RendimientoViewModel : INotifyPropertyChanged
    {
        private string _distanciaRecorrida;
        private string _litrosConsumidos;
        private string _precioPorLitro;

        private string _rendimiento;
        private string _costo;
        private string _categoriaRendimiento;

        public string DistanciaRecorrida
        {
            get => _distanciaRecorrida;
            set {_distanciaRecorrida = value;OnPropertyChanged();}
        }

        public string LitrosConsumidos
        {
            get => _litrosConsumidos;
            set { _litrosConsumidos = value; OnPropertyChanged(); }
        }

        public string PrecioPorLitro
        {
            get => _precioPorLitro;
            set { _precioPorLitro = value; OnPropertyChanged(); }
        }

        public string Rendimiento
        {
            get => _rendimiento;
            set { _rendimiento = value; OnPropertyChanged(); }
        }
        public string Costo
        {
            get => _costo;
            set { _costo = value; OnPropertyChanged(); }
        }

        public string CategoriaRendimiento
        {
            get => _categoriaRendimiento;
            set { _categoriaRendimiento = value; OnPropertyChanged(); }
        }

        public ICommand CalcularCommand { get; }

        public RendimientoViewModel()
        {
            CalcularCommand = new Command(Calcular);
        }

        private void Calcular() 
        {
            if(!double.TryParse(DistanciaRecorrida,out double distancia)||
                !double.TryParse(LitrosConsumidos, out double litros) ||
                !double.TryParse(PrecioPorLitro, out double precio)|| distancia <= 0 || litros <= 0 || precio <= 0)
            {
                Rendimiento = "Entrada inválida";
                Costo = "Entrada inválida";
                CategoriaRendimiento = "Entrada inválida";
                return;
            }
            var vehiculo = new Vehiculo
            {
                distanciaRecorrida = distancia,
                litrosConsumidos = litros,
                precioPorLitro = precio
            };
            double rendimiento = vehiculo.CalcularRendimiento();
            Rendimiento =$"Rendimiento: {rendimiento:F2} km/L";

            double costo = vehiculo.CalcularCosto();
            Costo = $"Costo: ${costo:F2}";

            CategoriaRendimiento = vehiculo.CategoriaRendimiento();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
         => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
