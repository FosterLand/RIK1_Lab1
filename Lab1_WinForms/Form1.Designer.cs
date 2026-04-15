namespace Lab1_WinForms;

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
        this.label1 = new System.Windows.Forms.Label();
        this.MoneyAmountTextBox1 = new System.Windows.Forms.TextBox();
        this.label2 = new System.Windows.Forms.Label();
        this.DepositPercentageTextBox = new System.Windows.Forms.TextBox();
        this.label3 = new System.Windows.Forms.Label();
        this.DepositMonths = new System.Windows.Forms.TextBox();
        this.button1 = new System.Windows.Forms.Button();
        this.label4 = new System.Windows.Forms.Label();
        this.MoneyAmountTextBox2 = new System.Windows.Forms.TextBox();
        this.label5 = new System.Windows.Forms.Label();
        this.CreditPercentageTextBox = new System.Windows.Forms.TextBox();
        this.label6 = new System.Windows.Forms.Label();
        this.CreditMonths = new System.Windows.Forms.TextBox();
        this.button2 = new System.Windows.Forms.Button();
        this.button3 = new System.Windows.Forms.Button();
        this.ResultBox = new System.Windows.Forms.TextBox();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(50, 30);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(80, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "Сума депозиту";
        // 
        // MoneyAmountTextBox1
        // 
        this.MoneyAmountTextBox1.Location = new System.Drawing.Point(50, 50);
        this.MoneyAmountTextBox1.Name = "MoneyAmountTextBox1";
        this.MoneyAmountTextBox1.Size = new System.Drawing.Size(100, 23);
        this.MoneyAmountTextBox1.TabIndex = 1;
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(50, 80);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(100, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "Річна ставка (%)";
        // 
        // DepositPercentageTextBox
        // 
        this.DepositPercentageTextBox.Location = new System.Drawing.Point(50, 100);
        this.DepositPercentageTextBox.Name = "DepositPercentageTextBox";
        this.DepositPercentageTextBox.Size = new System.Drawing.Size(100, 23);
        this.DepositPercentageTextBox.TabIndex = 3;
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(50, 130);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(90, 15);
        this.label3.TabIndex = 4;
        this.label3.Text = "Термін (місяці)";
        // 
        // DepositMonths
        // 
        this.DepositMonths.Location = new System.Drawing.Point(50, 150);
        this.DepositMonths.Name = "DepositMonths";
        this.DepositMonths.Size = new System.Drawing.Size(100, 23);
        this.DepositMonths.TabIndex = 5;
        // 
        // button1
        // 
        this.button1.Location = new System.Drawing.Point(50, 180);
        this.button1.Name = "button1";
        this.button1.Size = new System.Drawing.Size(120, 23);
        this.button1.TabIndex = 6;
        this.button1.Text = "Розрахувати депозит";
        this.button1.UseVisualStyleBackColor = true;
        this.button1.Click += new System.EventHandler(this.button1_Click);
        // 
        // label4
        // 
        this.label4.AutoSize = true;
        this.label4.Location = new System.Drawing.Point(400, 30);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(70, 15);
        this.label4.TabIndex = 7;
        this.label4.Text = "Сума кредиту";
        // 
        // MoneyAmountTextBox2
        // 
        this.MoneyAmountTextBox2.Location = new System.Drawing.Point(400, 50);
        this.MoneyAmountTextBox2.Name = "MoneyAmountTextBox2";
        this.MoneyAmountTextBox2.Size = new System.Drawing.Size(100, 23);
        this.MoneyAmountTextBox2.TabIndex = 8;
        // 
        // label5
        // 
        this.label5.AutoSize = true;
        this.label5.Location = new System.Drawing.Point(400, 80);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(100, 15);
        this.label5.TabIndex = 9;
        this.label5.Text = "Річна ставка (%)";
        // 
        // CreditPercentageTextBox
        // 
        this.CreditPercentageTextBox.Location = new System.Drawing.Point(400, 100);
        this.CreditPercentageTextBox.Name = "CreditPercentageTextBox";
        this.CreditPercentageTextBox.Size = new System.Drawing.Size(100, 23);
        this.CreditPercentageTextBox.TabIndex = 10;
        // 
        // label6
        // 
        this.label6.AutoSize = true;
        this.label6.Location = new System.Drawing.Point(400, 130);
        this.label6.Name = "label6";
        this.label6.Size = new System.Drawing.Size(90, 15);
        this.label6.TabIndex = 11;
        this.label6.Text = "Термін (місяці)";
        // 
        // CreditMonths
        // 
        this.CreditMonths.Location = new System.Drawing.Point(400, 150);
        this.CreditMonths.Name = "CreditMonths";
        this.CreditMonths.Size = new System.Drawing.Size(100, 23);
        this.CreditMonths.TabIndex = 12;
        // 
        // button2
        // 
        this.button2.Location = new System.Drawing.Point(400, 180);
        this.button2.Name = "button2";
        this.button2.Size = new System.Drawing.Size(120, 23);
        this.button2.TabIndex = 13;
        this.button2.Text = "Розрахувати кредит";
        this.button2.UseVisualStyleBackColor = true;
        this.button2.Click += new System.EventHandler(this.button2_Click);
        // 
        // ResultBox
        // 
        this.ResultBox.Location = new System.Drawing.Point(50, 220);
        this.ResultBox.Multiline = true;
        this.ResultBox.Name = "ResultBox";
        this.ResultBox.ReadOnly = true;
        this.ResultBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.ResultBox.Size = new System.Drawing.Size(700, 200);
        this.ResultBox.TabIndex = 14;
        // 
        // button3
        // 
        this.button3.Location = new System.Drawing.Point(50, 430);
        this.button3.Name = "button3";
        this.button3.Size = new System.Drawing.Size(150, 23);
        this.button3.TabIndex = 15;
        this.button3.Text = "Завантажити розрахунок";
        this.button3.UseVisualStyleBackColor = true;
        this.button3.Click += new System.EventHandler(this.button3_Click);
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.ResultBox);
        this.Controls.Add(this.button3);
        this.Controls.Add(this.button2);
        this.Controls.Add(this.CreditMonths);
        this.Controls.Add(this.label6);
        this.Controls.Add(this.CreditPercentageTextBox);
        this.Controls.Add(this.label5);
        this.Controls.Add(this.MoneyAmountTextBox2);
        this.Controls.Add(this.label4);
        this.Controls.Add(this.button1);
        this.Controls.Add(this.DepositMonths);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.DepositPercentageTextBox);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.MoneyAmountTextBox1);
        this.Controls.Add(this.label1);
        this.Name = "Form1";
        this.Text = "Калькулятор кредиту та депозиту";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox MoneyAmountTextBox1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox DepositPercentageTextBox;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox DepositMonths;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox MoneyAmountTextBox2;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.TextBox CreditPercentageTextBox;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.TextBox CreditMonths;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.TextBox ResultBox;
    private System.Windows.Forms.Button button3;
}
