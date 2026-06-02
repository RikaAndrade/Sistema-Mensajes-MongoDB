
namespace Mensajes
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dataGridView1 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            textBoxIdTelefono = new TextBox();
            textBoxNumTelefono = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxCompania = new TextBox();
            buttonDelete = new Button();
            label4 = new Label();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(332, 26);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(681, 322);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(24, 294);
            button1.Name = "button1";
            button1.Size = new Size(138, 29);
            button1.TabIndex = 1;
            button1.Text = "Añadir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(332, 371);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "Consulta";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBoxIdTelefono
            // 
            textBoxIdTelefono.Location = new Point(147, 26);
            textBoxIdTelefono.Name = "textBoxIdTelefono";
            textBoxIdTelefono.Size = new Size(125, 27);
            textBoxIdTelefono.TabIndex = 3;
            // 
            // textBoxNumTelefono
            // 
            textBoxNumTelefono.Location = new Point(147, 120);
            textBoxNumTelefono.Name = "textBoxNumTelefono";
            textBoxNumTelefono.Size = new Size(125, 27);
            textBoxNumTelefono.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 26);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 5;
            label1.Text = "Insertar Id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 120);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 6;
            label2.Text = "Numtelefono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 210);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 7;
            label3.Text = "Compañia";
            // 
            // textBoxCompania
            // 
            textBoxCompania.Location = new Point(147, 210);
            textBoxCompania.Name = "textBoxCompania";
            textBoxCompania.Size = new Size(125, 27);
            textBoxCompania.TabIndex = 8;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(24, 423);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(138, 29);
            buttonDelete.TabIndex = 9;
            buttonDelete.Text = "Eliminar";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(741, 328);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 10;
            // 
            // button3
            // 
            button3.Location = new Point(24, 354);
            button3.Name = "button3";
            button3.Size = new Size(138, 29);
            button3.TabIndex = 11;
            button3.Text = "Actualizar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(609, 371);
            button4.Name = "button4";
            button4.Size = new Size(132, 29);
            button4.TabIndex = 12;
            button4.Text = "Consulta por id";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(864, 371);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 13;
            button5.Text = "Nuevo Detalle";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1142, 492);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(label4);
            Controls.Add(buttonDelete);
            Controls.Add(textBoxCompania);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxNumTelefono);
            Controls.Add(textBoxIdTelefono);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private Button button2;
        private TextBox textBoxIdTelefono;
        private TextBox textBoxNumTelefono;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxCompania;
        private Button buttonDelete;
        private Label label4;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}
