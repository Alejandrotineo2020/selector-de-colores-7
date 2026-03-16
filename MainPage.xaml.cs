using Microsoft.Maui.Graphics;


namespace selectordecolores
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

   
        private void OnColorChanged(object sender, EventArgs e)
        {
            string seleccion = ColorPicker.SelectedItem.ToString();
            Color colorFinal = Colors.Gray;

            switch (seleccion)
            {

                case "Rojo":
                    colorFinal = Color.FromArgb("#FF5252");
                    break;
                case "Rosado":
                    colorFinal = Color.FromArgb("#FF4881");
                    break;
                case "Amarillo":
                    colorFinal = Color.FromArgb("#FFD740");
                    break;
                case "Azul":
                    colorFinal = Color.FromArgb("#448AFF");
                    break;
                case "Verde":
                    colorFinal = Color.FromArgb("#69F0AE");
                    break;
                case "Morado":
                    colorFinal = Color.FromArgb("#E040FB");
                    break;
                case "Naranja":
                    colorFinal = Color.FromArgb("#FFAB40");
                    break;

            }

            DisplayFrame.BackgroundColor = colorFinal;
            DisplayFrame.BackgroundColor = colorFinal.WithLuminosity(0.4f);

            ColorStatus.Text = seleccion.ToUpper();
            ColorStatus.TextColor = Colors.White;

            DisplayFrame.ScaleTo(1.1, 100).ContinueWith(t => DisplayFrame.ScaleTo(1.0, 100));


        }
    }
}