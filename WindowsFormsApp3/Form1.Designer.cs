namespace WindowsFormsApp3
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.tile2 = new WindowsFormsApp3.MotorbikeTile();
            this.tile1 = new WindowsFormsApp3.MotorbikeTile();
            this.textBoxBrand = new System.Windows.Forms.TextBox();
            this.buttonFilter = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxPriceMin = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxPriceMax = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxMileageMax = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxMileageMin = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnPrev
            // 
            this.btnPrev.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPrev.Location = new System.Drawing.Point(43, 407);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(142, 128);
            this.btnPrev.TabIndex = 0;
            this.btnPrev.Text = "←";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click_1);
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnNext.Location = new System.Drawing.Point(1218, 406);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(139, 129);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "→";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click_1);
            // 
            // tile2
            // 
            this.tile2.Location = new System.Drawing.Point(756, 132);
            this.tile2.Name = "tile2";
            this.tile2.Size = new System.Drawing.Size(430, 515);
            this.tile2.TabIndex = 3;
            // 
            // tile1
            // 
            this.tile1.Location = new System.Drawing.Point(220, 132);
            this.tile1.Name = "tile1";
            this.tile1.Size = new System.Drawing.Size(430, 515);
            this.tile1.TabIndex = 2;
            // 
            // textBoxBrand
            // 
            this.textBoxBrand.Location = new System.Drawing.Point(394, 651);
            this.textBoxBrand.Name = "textBoxBrand";
            this.textBoxBrand.Size = new System.Drawing.Size(160, 22);
            this.textBoxBrand.TabIndex = 4;
            this.textBoxBrand.TextChanged += new System.EventHandler(this.textBoxBrand_TextChanged);
            // 
            // buttonFilter
            // 
            this.buttonFilter.Location = new System.Drawing.Point(612, 694);
            this.buttonFilter.Name = "buttonFilter";
            this.buttonFilter.Size = new System.Drawing.Size(128, 23);
            this.buttonFilter.TabIndex = 5;
            this.buttonFilter.Text = "Отфильтровать";
            this.buttonFilter.UseVisualStyleBackColor = true;
            this.buttonFilter.Click += new System.EventHandler(this.buttonFilter_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(639, 732);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(75, 23);
            this.buttonReset.TabIndex = 6;
            this.buttonReset.Text = "Сброс";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(262, 653);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Фильтр по бренду";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(262, 694);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Цена от";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBoxPriceMin
            // 
            this.textBoxPriceMin.Location = new System.Drawing.Point(394, 692);
            this.textBoxPriceMin.Name = "textBoxPriceMin";
            this.textBoxPriceMin.Size = new System.Drawing.Size(160, 22);
            this.textBoxPriceMin.TabIndex = 8;
            this.textBoxPriceMin.TextChanged += new System.EventHandler(this.textBoxPriceMin_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(262, 722);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "Цена до";
            // 
            // textBoxPriceMax
            // 
            this.textBoxPriceMax.Location = new System.Drawing.Point(394, 720);
            this.textBoxPriceMax.Name = "textBoxPriceMax";
            this.textBoxPriceMax.Size = new System.Drawing.Size(160, 22);
            this.textBoxPriceMax.TabIndex = 16;
            this.textBoxPriceMax.TextChanged += new System.EventHandler(this.textBoxPriceMax_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(262, 792);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.TabIndex = 23;
            this.label3.Text = "Пробег до";
            // 
            // textBoxMileageMax
            // 
            this.textBoxMileageMax.Location = new System.Drawing.Point(394, 790);
            this.textBoxMileageMax.Name = "textBoxMileageMax";
            this.textBoxMileageMax.Size = new System.Drawing.Size(160, 22);
            this.textBoxMileageMax.TabIndex = 22;
            this.textBoxMileageMax.TextChanged += new System.EventHandler(this.textBoxMileageMax_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(262, 764);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "Пробег от";
            // 
            // textBoxMileageMin
            // 
            this.textBoxMileageMin.Location = new System.Drawing.Point(394, 762);
            this.textBoxMileageMin.Name = "textBoxMileageMin";
            this.textBoxMileageMin.Size = new System.Drawing.Size(160, 22);
            this.textBoxMileageMin.TabIndex = 18;
            this.textBoxMileageMin.TextChanged += new System.EventHandler(this.textBoxMileageMin_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 856);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxMileageMax);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxMileageMin);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxPriceMax);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxPriceMin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.buttonFilter);
            this.Controls.Add(this.textBoxBrand);
            this.Controls.Add(this.tile2);
            this.Controls.Add(this.tile1);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrev);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private MotorbikeTile tile1;
        private MotorbikeTile tile2;
        private System.Windows.Forms.TextBox textBoxBrand;
        private System.Windows.Forms.Button buttonFilter;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxPriceMin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxPriceMax;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxMileageMax;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxMileageMin;
    }
}

