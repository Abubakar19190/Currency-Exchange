using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using RestSharp;

namespace WinFormsApp9
{
    public partial class Form1 : Form
    {
        private Dictionary<string, double> _currencies = new Dictionary<string, double>();
        public Form1()
        {
            InitializeComponent();

            var currencies = latestCurrencies();
            dynamic responseObject = JsonConvert.DeserializeObject(currencies);
            foreach (var item in responseObject.data)
            {
                Scombo.Items.Add(item.First.code.ToString());
                Dcombo.Items.Add(item.First.code.ToString());
                _currencies.Add(item.First.code.ToString(), item.First.value.Value);
            }

        }
        private string latestCurrencies()
        {

            var client = new RestClient("https://api.currencyapi.com/v3/latest");

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("apikey", "cur_live_OURMttJChy9AyLMzePbxkPqVOM5GYdbCoecUkLQG");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            return response.Content;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var selectedSourceCurreny = Scombo.SelectedItem;
            var selectedDestCurreny = Dcombo.SelectedItem;
            var amount = double.Parse(textBox1.Text);
            var sourceCurrencyExchangeRate = _currencies.First(c => c.Key == selectedSourceCurreny).Value;
            var destinationCurrencyExchangeRate = _currencies.First(c => c.Key == selectedDestCurreny).Value;
            var calculetedAmount = (amount * sourceCurrencyExchangeRate) * destinationCurrencyExchangeRate;

            label3.Text = $"Result: {calculetedAmount} {_currencies.First(c => c.Key == selectedDestCurreny).Key}";
        }

    }
}