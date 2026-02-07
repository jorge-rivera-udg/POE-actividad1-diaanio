using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiaAno
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcularDatos_Click(object sender, EventArgs e)
        {
            int dia = int.Parse(txtDia.Text);
            String fecha ="";

            if (dia < 1 && dia > 366)
            {
                lblFecha.Text = "Dia no valido";
                lblZodiaco.Text = "";
                lblEstacion.Text = "";
                lblFestivo.Text = "";
                return;
            }
            else if(dia < 32)
            {
                fecha = calcularDiaMes(dia, 0);
            }
            else if (dia < 60)
            {
                fecha = calcularDiaMes(dia, 31);
            }
            else if (dia < 91)
            {
                fecha = calcularDiaMes(dia, 59);
            }
            else if (dia < 121)
            {
                fecha = calcularDiaMes(dia, 90);
            }
            else if (dia < 152)
            {
                fecha = calcularDiaMes(dia, 120);
            }
            else if (dia < 182)
            {
                fecha = calcularDiaMes(dia, 151);
            }
            else if (dia < 213)
            {
                fecha = calcularDiaMes(dia, 181);
            }
            else if (dia < 244)
            {
                fecha = calcularDiaMes(dia, 212);
            }
            else if (dia < 275)
            {
                fecha = calcularDiaMes(dia, 243);
            }
            else if (dia < 305)
            {
                fecha = calcularDiaMes(dia, 274);
            }
            else if (dia < 335)
            {
                fecha = calcularDiaMes(dia, 304);
            }
            else
            {
                fecha = calcularDiaMes(dia, 334);
            }

            lblFecha.Text = fecha;
            lblEstacion.Text = calcularEstacion(dia);
            lblZodiaco.Text = calcularZodiaco(dia);
            lblFestivo.Text = calcularFestivo(dia);

        }

        private String calcularDiaMes(int  dia, int mes) 
        {
            String diaMes = "";
            int tmp = dia-mes;
            switch (mes)
            {
                case 0:
                    diaMes = "Enero " + tmp;
                    break;
                case 31:
                    diaMes = "Febrero " + tmp;
                    break;
                case 59:
                    diaMes = "Marzo " + tmp;
                    break;
                case 90:
                    diaMes = "Abril " + tmp;
                    break;
                case 120:
                    diaMes = "Mayo " + tmp;
                    break;
                case 151:
                    diaMes = "Junio " + tmp;
                    break;
                case 181:
                    diaMes = "Julio " + tmp;
                    break;
                case 212:
                    diaMes = "Agosto " + tmp;
                    break;
                case 243:
                    diaMes = "Septiembre " + tmp;
                    break;
                case 274:
                    diaMes = "Octubre " + tmp;
                    break;
                case 304:
                    diaMes = "Noviembre " + tmp;
                    break;
                case 334:
                    diaMes = "Diciembre " + tmp;
                    break;
            }
            return diaMes;
        }
        private String calcularEstacion(int dia)
        {
            String estacion = "";
            if (dia >= 80 && dia <= 171)
            {
                estacion = "Primavera";
            }
            else if (dia >= 172 && dia <= 264)
            {
                estacion = "Verano";
            }
            else if (dia >= 265 && dia <= 355)
            {
                estacion = "Otoño";
            }
            else
            {
                estacion = "Invierno";
            }
            return estacion;
        }

        private String calcularZodiaco(int dia)
        {
            String zodiaco = string.Format("%d",dia);
            if (dia >= 1 && dia <= 20)
            {
                zodiaco = "Capricornio";
            }
            else if (dia >= 21 && dia <= 51)
            {
                zodiaco = "Acuario";
            }
            else if (dia >= 52 && dia <= 79)
            {
                zodiaco = "Piscis";
            }
            else if (dia >= 80 && dia <= 110)
            {
                zodiaco = "Aries";
            }
            else if (dia >= 111 && dia <= 141)
            {
                zodiaco = "Tauro";
            }
            else if (dia >= 142 && dia <= 172)
            {
                zodiaco = "Géminis";
            }
            else if (dia >= 173 && dia <= 204)
            {
                zodiaco = "Cáncer";
            }
            else if (dia >= 205 && dia <= 235)
            {
                zodiaco = "Leo";
            }
            else if (dia >= 236 && dia <= 266)
            {
                zodiaco = "Virgo";
            }
            else if (dia >= 267 && dia <= 296)
            {
                zodiaco = "Libra";
            }
            else if (dia >= 297 && dia <= 326)
            {
                zodiaco = "Escorpio";
            }
            else if (dia >= 327 && dia <= 355)
            {
                zodiaco = "Sagitario";
            } 
            else 
            {
                zodiaco = "Capricornio";
            }

            return zodiaco;
        }

        private String calcularFestivo(int dia)
        {
            switch (dia)
            {
                case 1:
                    return "Ano nuevo";
                case 6:
                    return "Dia de reyes";
                case 33:
                    return "Dia de la candelaria";
                case 36:
                    return "Aniversario de la constitucion de 1917";
                case 55:
                    return "Dia de la bandera";
                case 80:
                    return "Natalicio de Benito Juarez";
                case 106:
                    return "Jueves santo";
                case 107:
                    return "Viernes santo";
                case 120:
                    return "Dia del nino";
                case 121:
                    return "Dia del trabajo";
                case 130:
                    return "Dia de la madre";
                case 259:
                    return "Aniversario de la Independencia de Mexico";
                case 295:
                    return "Dia de la raza";
                case 306:
                    return "Dia de muertos";
                case 324:
                    return "Aniversario de la Revolucion Mexicana";
                case 346:
                    return "Aniversario de la Virgen de Zapopan";
                case 359:
                    return "Navidad/Noche buena";
                default:
                    return "----";

            }
        }

    }
}
