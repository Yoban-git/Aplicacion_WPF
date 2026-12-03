using App_Escritorio1.Data.Repositories;
using App_Escritorio1.Models;
using App_Escritorio1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;

namespace App_Escritorio1.ViewModels
{
    public partial class FacturasViewModel : ObservableObject
    {
        private const string TodosLosPaises = "(Todos)";
        private readonly IFacturaRepository _repo;
        private readonly IExcelService _excel;
        [ObservableProperty] private DateTime desde = new(2021, 1, 1);
        [ObservableProperty] private DateTime hasta = DateTime.Today;
        [ObservableProperty] private string paisSeleccionado = TodosLosPaises;
        [ObservableProperty] private decimal totalGeneral;
        [ObservableProperty] private bool estaCargando;

        public FacturasViewModel(IFacturaRepository repo, IExcelService excel)
        {
            _repo = repo;
            _excel = excel;
        }

        public ObservableCollection<string> Paises { get; } = new();
        public ObservableCollection<Factura> Facturas { get; } = new();

        [RelayCommand]
        private async Task CargarPaisesAsync()
        {
            try
            {
                Paises.Clear();
                Paises.Add(TodosLosPaises);
                foreach (var p in await _repo.ObtenerPaisesAsync())
                    Paises.Add(p);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"No se pudo conectar a la base de datos:\n{ex.Message}",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task ConsultarAsync()
        {
            if (Desde > Hasta)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la final.");
                return;
            }

            try
            {
                EstaCargando = true;
                Facturas.Clear();

                string? pais = PaisSeleccionado == TodosLosPaises ? null : PaisSeleccionado;
                var datos = await _repo.ObtenerPorFechaAsync(Desde, Hasta, pais);

                foreach (var f in datos)
                    Facturas.Add(f);

                TotalGeneral = Facturas.Sum(f => f.Total);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error de base de datos:\n{ex.Message}",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                EstaCargando = false;
            }
        }

        [RelayCommand]
        private async Task ExportarExcelAsync()
        {
            if (Facturas.Count == 0)
            {
                MessageBox.Show("Primero consulta datos para exportar.");
                return;
            }

            var dialogo = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Facturas_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (dialogo.ShowDialog() != true) return;

            try
            {
                var copia = Facturas.ToList();
                await Task.Run(() => _excel.ExportarFacturas(copia, Desde, Hasta, dialogo.FileName));
                MessageBox.Show("Reporte generado correctamente.");
            }
            catch (IOException)
            {
                MessageBox.Show("No se pudo guardar el archivo. ¿Está abierto en Excel?");
            }
        }
    }
}
