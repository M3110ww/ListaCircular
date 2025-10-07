using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ListaCircular
{
    public partial class MainWindow : Window
    {
        List<string> lista = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtNodo_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtNodo.Text == "Ingrese valor del nodo")
            {
                txtNodo.Text = "";
                txtNodo.Foreground = Brushes.Black;
            }
        }

        private void txtNodo_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNodo.Text))
            {
                txtNodo.Text = "Ingrese valor del nodo";
                txtNodo.Foreground = Brushes.Gray;
            }
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            var valor = txtNodo.Text.Trim();
            if (string.IsNullOrEmpty(valor) || valor == "Ingrese valor del nodo")
            {
                MessageBox.Show("Ingrese valor");
                return;
            }

            lista.Add(valor);
            txtNodo.Text = "";
            Dibujar();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var valor = txtNodo.Text.Trim();
            if (lista.Remove(valor))
                MessageBox.Show("Eliminado");
            else
                MessageBox.Show("No encontrado");

            txtNodo.Text = "";
            Dibujar();
        }

        private void BtnModificar_Click(object sender, RoutedEventArgs e)
        {
            if (lista.Count == 0)
            {
                MessageBox.Show("Lista vacía");
                return;
            }

            var nuevoValor = txtNodo.Text.Trim();
            if (string.IsNullOrEmpty(nuevoValor) || nuevoValor == "Ingrese valor del nodo")
            {
                MessageBox.Show("Ingrese valor nuevo");
                return;
            }

            lista[lista.Count - 1] = nuevoValor;
            txtNodo.Text = "";
            Dibujar();
        }

        private void Dibujar()
        {
            canvasLista.Children.Clear();
            if (lista.Count == 0) return;

            double ancho = canvasLista.ActualWidth;
            double alto = canvasLista.ActualHeight;
            double cx = ancho / 2;
            double cy = alto / 2;

            if (ancho == 0 || alto == 0)
            {
                cx = 370;
                cy = 160;
            }

            double radio = Math.Min(cx, cy) - 60;
            int n = lista.Count;
            double paso = 2 * Math.PI / n;

            for (int i = 0; i < n; i++)
            {
                double angulo = i * paso - Math.PI / 2;
                double x = cx + radio * Math.Cos(angulo);
                double y = cy + radio * Math.Sin(angulo);

                double angulo2 = ((i + 1) % n) * paso - Math.PI / 2;
                double x2 = cx + radio * Math.Cos(angulo2);
                double y2 = cy + radio * Math.Sin(angulo2);

                var linea = new Line
                {
                    X1 = x,
                    Y1 = y,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 2
                };
                canvasLista.Children.Add(linea);

                var circulo = new Ellipse
                {
                    Width = 46,
                    Height = 46,
                    Stroke = Brushes.DodgerBlue,
                    StrokeThickness = 2,
                    Fill = Brushes.LightSkyBlue
                };
                Canvas.SetLeft(circulo, x - 23);
                Canvas.SetTop(circulo, y - 23);
                canvasLista.Children.Add(circulo);

                var texto = new System.Windows.Controls.TextBlock
                {
                    Text = lista[i],
                    FontWeight = FontWeights.Bold,
                    FontSize = 12
                };
                Canvas.SetLeft(texto, x - 8);
                Canvas.SetTop(texto, y - 8);
                canvasLista.Children.Add(texto);
            }
        }
    }
}
