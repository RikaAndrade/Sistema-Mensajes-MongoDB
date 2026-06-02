using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Driver;
using Mensajes.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Extensions.Configuration;

namespace Mensajes
{
    public partial class Form1 : Form
    {
        private readonly IMongoCollection<Mensaje> _mensajesCollection;

        public Form1()
        {
            InitializeComponent();

            // Cadena de conexión a MongoDB Atlas

            var configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

            string connectionString = configuration["MongoDB:ConnectionString"];
            string databaseName = configuration["MongoDB:DatabaseName"];
            string collectionName = configuration["MongoDB:CollectionName"];

            var client = new MongoClient(connectionString);

            var database = client.GetDatabase(databaseName);

            _mensajesCollection = database.GetCollection<Mensaje>(collectionName);

            // Configurar el DataGridView
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        public void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        //boton añadir valores
        public void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBoxIdTelefono.Text, out int idTelefono))
                {
                    MessageBox.Show("Ingrese un ID válido.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxNumTelefono.Text))
                {
                    MessageBox.Show("Ingrese un número de teléfono.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxCompania.Text))
                {
                    MessageBox.Show("Ingrese una compañía.");
                    return;
                }

                var detalles = new List<Detalle>
        {
            new Detalle
            {
                numtelefono = textBoxNumTelefono.Text,
                compañia = textBoxCompania.Text
            }
        };

                var mensaje = new Mensaje
                {
                    idtelefono = idTelefono,
                    detalles = detalles
                };

                _mensajesCollection.InsertOne(mensaje);

                MessageBox.Show("Registro guardado correctamente.");

                textBoxIdTelefono.Clear();
                textBoxNumTelefono.Clear();
                textBoxCompania.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //Boton mostrar detalles
        public void button2_Click(object sender, EventArgs e)
        {
            var mensajes = _mensajesCollection.Find(_ => true).ToList();

            // Crear una lista de objetos anónimos para mostrar los detalles
            var mensajesParaMostrar = mensajes.Select(m => new
            {
                IdTelefono = m.idtelefono,
                Detalles = string.Join(", ", m.detalles.Select(d => d.ToString()))
            }).ToList();

            dataGridView1.DataSource = mensajesParaMostrar;
        }

        public void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBoxIdTelefono.Text, out int idTelefono))
                {
                    MessageBox.Show("Ingrese un ID válido.");
                    return;
                }

                var deleteResult = _mensajesCollection.DeleteOne(m => m.idtelefono == idTelefono);

                if (deleteResult.DeletedCount > 0)
                    MessageBox.Show("Documento eliminado correctamente.");
                else
                    MessageBox.Show("No se encontró ningún documento.");

                textBoxIdTelefono.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //Boton Actualizar
        public void button3_Click(object sender, EventArgs e)
        {
            // Leer valores de los textboxes
            if (!int.TryParse(textBoxIdTelefono.Text, out int idTelefono))
            {
                MessageBox.Show("Ingrese un ID válido.");
                return;
            }
            string numTelefono = textBoxNumTelefono.Text;
            string compania = textBoxCompania.Text;

            var nuevosDetalles = new List<Detalle>
            {
                new Detalle { numtelefono = numTelefono, compañia = compania }
            };

            // Actualizar el documento  con el idTelefono
            var updateDefinition = Builders<Mensaje>.Update.Set(m => m.detalles, nuevosDetalles);
            var updateResult = _mensajesCollection.UpdateOne(m => m.idtelefono == idTelefono, updateDefinition);

            if (updateResult.ModifiedCount > 0)
            {
                MessageBox.Show("Documento actualizado correctamente.");
            }
            else
            {
                MessageBox.Show("No se encontró ningún documento con ese idTelefono.");
            }

            // Limpiar los textboxes después de actualizar los datos
            textBoxIdTelefono.Clear();
            textBoxNumTelefono.Clear();
            textBoxCompania.Clear();
        }


        //Boton de buscar por id
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBoxIdTelefono.Text, out int idTelefono))
                {
                    MessageBox.Show("Ingrese un ID válido.");
                    return;
                }

                var mensajes = _mensajesCollection
                    .Find(m => m.idtelefono == idTelefono)
                    .ToList();

                if (mensajes.Count > 0)
                {
                    var mensajesParaMostrar = mensajes.Select(m => new
                    {
                        IdTelefono = m.idtelefono,
                        Detalles = string.Join(", ", m.detalles.Select(d => d.ToString()))
                    }).ToList();

                    dataGridView1.DataSource = mensajesParaMostrar;
                }
                else
                {
                    MessageBox.Show("No se encontraron registros.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            textBoxIdTelefono.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBoxIdTelefono.Text, out int idTelefono))
                {
                    MessageBox.Show("Ingrese un ID válido.");
                    return;
                }
                string numTelefono = textBoxNumTelefono.Text;
                string compania = textBoxCompania.Text;

                // Crear el nuevo detalle
                var nuevoDetalle = new Detalle
                {
                    numtelefono = numTelefono,
                    compañia = compania
                };

                // Añadir el nuevo detalle al documento existente usando Push
                var updateDefinition = Builders<Mensaje>.Update.Push(m => m.detalles, nuevoDetalle);
                var updateResult = _mensajesCollection.UpdateOne(m => m.idtelefono == idTelefono, updateDefinition);

                if (updateResult.ModifiedCount > 0)
                {
                    MessageBox.Show("Detalle agregado correctamente.");
                }
                else
                {
                    MessageBox.Show("No se encontró ningún documento con ese idTelefono.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, introduce un ID válido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }

            // Limpiar los textboxes después de actualizar
            textBoxIdTelefono.Clear();
            textBoxNumTelefono.Clear();
            textBoxCompania.Clear();
        }
        }
    }

