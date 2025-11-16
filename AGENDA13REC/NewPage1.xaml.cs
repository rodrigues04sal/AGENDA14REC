using Microsoft.Maui.Controls;

namespace AGENDA13REC;

public partial class NewPage1 : ContentPage
{
    private readonly DateTime MinDate = DateTime.Today;
    private readonly DateTime MaxDate = DateTime.Today.AddMonths(6);

    public NewPage1()
    {
        InitializeComponent();

        checkinDatePicker.MinimumDate = MinDate;
        checkinDatePicker.MaximumDate = MaxDate;

        checkoutDatePicker.MinimumDate = MinDate;
        checkoutDatePicker.MaximumDate = MaxDate;

        checkinDatePicker.Date = MinDate;
        checkoutDatePicker.Date = MinDate.AddDays(1);

        AdultosLabel.Text = "1 adulto";
        CriancasLabel.Text = "0 crianças";
    }

    private void OnValueChanged(object sender, EventArgs e)
    {
        AdultosLabel.Text = $"{(int)AdultosStepper.Value} adulto{(AdultosStepper.Value > 1 ? "s" : "")}";
        CriancasLabel.Text = $"{(int)CriancasStepper.Value} criança{(CriancasStepper.Value > 1 ? "s" : "")}";
    }

    // ✔ COMPATÍVEL COM .NET MAUI 10
    private async void ValidarDatas(object? sender, DateChangedEventArgs e)
    {
        // e.NewDate é DateTime? → precisa tratar null
        if (e.NewDate is null)
            return;

        // Corrigido: checkinDatePicker.Date pode ser nulo
        if (checkinDatePicker.Date is null || checkoutDatePicker.Date is null)
            return;

        DateTime checkin = checkinDatePicker.Date.Value;
        DateTime checkout = checkoutDatePicker.Date.Value;

        // (1) checkout depois do checkin
        if (checkout <= checkin)
        {
            await DisplayAlertAsync("Erro", "O checkout deve ser após o check-in.", "OK");
            checkoutDatePicker.Date = checkin.AddDays(1);
            return;
        }

        // (2) máximo 30 dias de reserva
        if ((checkout - checkin).TotalDays > 30)
        {
            await DisplayAlertAsync("Erro", "A reserva não pode exceder 30 dias.", "OK");
            checkoutDatePicker.Date = checkin.AddDays(30);
            return;
        }
    }

    private async void CalcularDiariaAsync(object sender, EventArgs e)
    {
        if (SuitePicker.SelectedIndex < 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione uma suíte.", "OK");
            return;
        }

        // Corrigido: checkinDatePicker.Date pode ser nulo
        if (checkinDatePicker.Date is null || checkoutDatePicker.Date is null)
        {
            await DisplayAlertAsync("Erro", "Selecione as datas de check-in e check-out.", "OK");
            return;
        }

        DateTime checkin = checkinDatePicker.Date.Value;
        DateTime checkout = checkoutDatePicker.Date.Value;

        int dias = (int)(checkout - checkin).TotalDays;

        if (dias <= 0)
        {
            await DisplayAlertAsync("Erro", "Período inválido.", "OK");
            return;
        }

        decimal diaria = SuitePicker.SelectedIndex switch
        {
            0 => 150m,
            1 => 300m,
            2 => 500m,
            _ => 150m
        };

        decimal total = diaria * dias;

        ResultadoLabel.Text = $"Total: R$ {total:N2} ({dias} dia(s))";
    }
}
