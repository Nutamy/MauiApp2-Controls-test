using System.Runtime.CompilerServices;

namespace MauiApp2_Controls_test
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            BirdPicker.ItemsSource = new string[]
            {
                "Duck",
                "Pigeon",
                "Penguin",
                "Ostrich",
                "Owl"
            };
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;
            CounterBtn.Text = $"Clicked {count} {(count == 1 ? "time" : "times")}";
            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void Entry_TextChanged(object? sender, TextChangedEventArgs e)
        {
            // Обновляем текст метки актуальным значением из Entry
            EnteredText.Text = $"Typed: {e.NewTextValue}";
        }

        private void Stepper_ValueChanged(object? sender, ValueChangedEventArgs e)
        {
            // e.NewValue имеет тип double
            StepperValue.Text = e.NewValue.ToString("F0"); // "F0" уберет знаки после запятой
        }

        private void Slider_ValueChanged(object? sender, ValueChangedEventArgs e)
        {
            SliderValue.Text = e.NewValue.ToString("F2"); // Оставим 2 знака для слайдера
        }

        private void AddBird_Clicked(object sender, EventArgs e)
        {
            Birds.Text = Birds.Text + BirdPicker.SelectedItem + Environment.NewLine;
        }
    }
}