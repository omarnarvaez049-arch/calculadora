using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculadora
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtDisplay;

        // Buttons
        private Button btnMC, btnMR, btnMPlus, btnMMinus, btnSqrt, btnPow;
        private Button btn7, btn8, btn9, btnDiv, btnLog, btnPi;
        private Button btn4, btn5, btn6, btnMul, btnPercent, btnInv;
        private Button btn1, btn2, btn3, btnMinus, btnSquare, btnNegate;
        private Button btn0, btnDot, btnEq, btnPlus, btnCE;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.btnMC = new System.Windows.Forms.Button();
            this.btnMR = new System.Windows.Forms.Button();
            this.btnMPlus = new System.Windows.Forms.Button();
            this.btnMMinus = new System.Windows.Forms.Button();
            this.btnSqrt = new System.Windows.Forms.Button();
            this.btnPow = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnDiv = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.btnPi = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnInv = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnSquare = new System.Windows.Forms.Button();
            this.btnNegate = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnDot = new System.Windows.Forms.Button();
            this.btnEq = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnCE = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtDisplay
            // 
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisplay.Location = new System.Drawing.Point(9, 9);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.Size = new System.Drawing.Size(382, 43);
            this.txtDisplay.TabIndex = 0;
            this.txtDisplay.Text = "0";
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnMC
            // 
            this.btnMC.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMC.Location = new System.Drawing.Point(9, 56);
            this.btnMC.Name = "btnMC";
            this.btnMC.Size = new System.Drawing.Size(60, 43);
            this.btnMC.TabIndex = 1;
            this.btnMC.Text = "MC";
            this.btnMC.UseVisualStyleBackColor = true;
            this.btnMC.Click += new System.EventHandler(this.BtnMC_Click);
            // 
            // btnMR
            // 
            this.btnMR.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMR.Location = new System.Drawing.Point(73, 56);
            this.btnMR.Name = "btnMR";
            this.btnMR.Size = new System.Drawing.Size(60, 43);
            this.btnMR.TabIndex = 2;
            this.btnMR.Text = "MR";
            this.btnMR.UseVisualStyleBackColor = true;
            this.btnMR.Click += new System.EventHandler(this.BtnMR_Click);
            // 
            // btnMPlus
            // 
            this.btnMPlus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMPlus.Location = new System.Drawing.Point(137, 56);
            this.btnMPlus.Name = "btnMPlus";
            this.btnMPlus.Size = new System.Drawing.Size(60, 43);
            this.btnMPlus.TabIndex = 3;
            this.btnMPlus.Text = "M+";
            this.btnMPlus.UseVisualStyleBackColor = true;
            this.btnMPlus.Click += new System.EventHandler(this.BtnMPlus_Click);
            // 
            // btnMMinus
            // 
            this.btnMMinus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMMinus.Location = new System.Drawing.Point(201, 56);
            this.btnMMinus.Name = "btnMMinus";
            this.btnMMinus.Size = new System.Drawing.Size(60, 43);
            this.btnMMinus.TabIndex = 4;
            this.btnMMinus.Text = "M-";
            this.btnMMinus.UseVisualStyleBackColor = true;
            this.btnMMinus.Click += new System.EventHandler(this.BtnMMinus_Click);
            // 
            // btnSqrt
            // 
            this.btnSqrt.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnSqrt.Location = new System.Drawing.Point(266, 56);
            this.btnSqrt.Name = "btnSqrt";
            this.btnSqrt.Size = new System.Drawing.Size(60, 43);
            this.btnSqrt.TabIndex = 5;
            this.btnSqrt.Text = "√";
            this.btnSqrt.UseVisualStyleBackColor = true;
            this.btnSqrt.Click += new System.EventHandler(this.BtnSqrt_Click);
            // 
            // btnPow
            // 
            this.btnPow.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPow.Location = new System.Drawing.Point(330, 56);
            this.btnPow.Name = "btnPow";
            this.btnPow.Size = new System.Drawing.Size(60, 43);
            this.btnPow.TabIndex = 6;
            this.btnPow.Tag = "^";
            this.btnPow.Text = "^";
            this.btnPow.UseVisualStyleBackColor = true;
            this.btnPow.Click += new System.EventHandler(this.BtnOperator_Click);
            // 
            // btn7
            // 
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn7.Location = new System.Drawing.Point(9, 104);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(60, 43);
            this.btn7.TabIndex = 7;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btn8
            // 
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn8.Location = new System.Drawing.Point(73, 104);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(60, 43);
            this.btn8.TabIndex = 8;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btn9
            // 
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn9.Location = new System.Drawing.Point(137, 104);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(60, 43);
            this.btn9.TabIndex = 9;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btnDiv
            // 
            this.btnDiv.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnDiv.Location = new System.Drawing.Point(201, 104);
            this.btnDiv.Name = "btnDiv";
            this.btnDiv.Size = new System.Drawing.Size(60, 43);
            this.btnDiv.TabIndex = 10;
            this.btnDiv.Tag = "/";
            this.btnDiv.Text = "÷";
            this.btnDiv.UseVisualStyleBackColor = true;
            this.btnDiv.Click += new System.EventHandler(this.BtnOperator_Click);
            // 
            // btnLog
            // 
            this.btnLog.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnLog.Location = new System.Drawing.Point(264, 105);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(60, 43);
            this.btnLog.TabIndex = 11;
            this.btnLog.Text = "Log";
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.BtnLog_Click);
            // 
            // btnPi
            // 
            this.btnPi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPi.Location = new System.Drawing.Point(331, 105);
            this.btnPi.Name = "btnPi";
            this.btnPi.Size = new System.Drawing.Size(60, 43);
            this.btnPi.TabIndex = 12;
            this.btnPi.Text = "π";
            this.btnPi.UseVisualStyleBackColor = true;
            this.btnPi.Click += new System.EventHandler(this.BtnPi_Click);
            // 
            // btn4
            // 
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn4.Location = new System.Drawing.Point(9, 152);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(60, 43);
            this.btn4.TabIndex = 13;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btn5
            // 
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn5.Location = new System.Drawing.Point(73, 152);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(60, 43);
            this.btn5.TabIndex = 14;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btn6
            // 
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn6.Location = new System.Drawing.Point(137, 152);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(60, 43);
            this.btn6.TabIndex = 15;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btnMul
            // 
            this.btnMul.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMul.Location = new System.Drawing.Point(201, 152);
            this.btnMul.Name = "btnMul";
            this.btnMul.Size = new System.Drawing.Size(60, 43);
            this.btnMul.TabIndex = 16;
            this.btnMul.Tag = "*";
            this.btnMul.Text = "×";
            this.btnMul.UseVisualStyleBackColor = true;
            this.btnMul.Click += new System.EventHandler(this.BtnOperator_Click);
            // 
            // btnPercent
            // 
            this.btnPercent.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPercent.Location = new System.Drawing.Point(327, 154);
            this.btnPercent.Name = "btnPercent";
            this.btnPercent.Size = new System.Drawing.Size(60, 43);
            this.btnPercent.TabIndex = 17;
            this.btnPercent.Text = "%";
            this.btnPercent.UseVisualStyleBackColor = true;
            this.btnPercent.Click += new System.EventHandler(this.BtnPercent_Click);
            // 
            // btnInv
            // 
            this.btnInv.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnInv.Location = new System.Drawing.Point(264, 152);
            this.btnInv.Name = "btnInv";
            this.btnInv.Size = new System.Drawing.Size(60, 43);
            this.btnInv.TabIndex = 18;
            this.btnInv.Text = "1/x";
            this.btnInv.UseVisualStyleBackColor = true;
            this.btnInv.Click += new System.EventHandler(this.BtnReciprocal_Click);
            // 
            // btn1
            // 
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn1.Location = new System.Drawing.Point(9, 199);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(60, 43);
            this.btn1.TabIndex = 19;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btn2
            // 
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn2.Location = new System.Drawing.Point(73, 199);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(60, 43);
            this.btn2.TabIndex = 20;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btn3
            // 
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn3.Location = new System.Drawing.Point(137, 199);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(60, 43);
            this.btn3.TabIndex = 21;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btnMinus
            // 
            this.btnMinus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMinus.Location = new System.Drawing.Point(139, 248);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(60, 43);
            this.btnMinus.TabIndex = 22;
            this.btnMinus.Text = "-";
            this.btnMinus.UseVisualStyleBackColor = true;
            this.btnMinus.Click += new System.EventHandler(this.BtnOperator_Click);
            // 
            // btnSquare
            // 
            this.btnSquare.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnSquare.Location = new System.Drawing.Point(266, 199);
            this.btnSquare.Name = "btnSquare";
            this.btnSquare.Size = new System.Drawing.Size(60, 43);
            this.btnSquare.TabIndex = 23;
            this.btnSquare.Text = "x²";
            this.btnSquare.UseVisualStyleBackColor = true;
            this.btnSquare.Click += new System.EventHandler(this.BtnSquare_Click);
            // 
            // btnNegate
            // 
            this.btnNegate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnNegate.Location = new System.Drawing.Point(330, 199);
            this.btnNegate.Name = "btnNegate";
            this.btnNegate.Size = new System.Drawing.Size(60, 91);
            this.btnNegate.TabIndex = 24;
            this.btnNegate.Text = "+/-";
            this.btnNegate.UseVisualStyleBackColor = true;
            this.btnNegate.Click += new System.EventHandler(this.BtnNegate_Click);
            // 
            // btn0
            // 
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn0.Location = new System.Drawing.Point(9, 247);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(60, 43);
            this.btn0.TabIndex = 25;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            this.btn0.Click += new System.EventHandler(this.BtnDigit_Click);
            // 
            // btnDot
            // 
            this.btnDot.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnDot.Location = new System.Drawing.Point(73, 247);
            this.btnDot.Name = "btnDot";
            this.btnDot.Size = new System.Drawing.Size(60, 43);
            this.btnDot.TabIndex = 26;
            this.btnDot.Text = ".";
            this.btnDot.UseVisualStyleBackColor = true;
            this.btnDot.Click += new System.EventHandler(this.BtnDecimal_Click);
            // 
            // btnEq
            // 
            this.btnEq.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnEq.Location = new System.Drawing.Point(12, 296);
            this.btnEq.Name = "btnEq";
            this.btnEq.Size = new System.Drawing.Size(246, 43);
            this.btnEq.TabIndex = 27;
            this.btnEq.Text = "=";
            this.btnEq.UseVisualStyleBackColor = true;
            this.btnEq.Click += new System.EventHandler(this.BtnEquals_Click);
            // 
            // btnPlus
            // 
            this.btnPlus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPlus.Location = new System.Drawing.Point(201, 201);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(60, 89);
            this.btnPlus.TabIndex = 28;
            this.btnPlus.Text = "+";
            this.btnPlus.UseVisualStyleBackColor = true;
            this.btnPlus.Click += new System.EventHandler(this.BtnOperator_Click);
            // 
            // btnCE
            // 
            this.btnCE.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnCE.Location = new System.Drawing.Point(267, 248);
            this.btnCE.Name = "btnCE";
            this.btnCE.Size = new System.Drawing.Size(60, 43);
            this.btnCE.TabIndex = 29;
            this.btnCE.Text = "CE";
            this.btnCE.UseVisualStyleBackColor = true;
            this.btnCE.Click += new System.EventHandler(this.BtnClearEntry_Click);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnBack.Location = new System.Drawing.Point(264, 296);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(127, 43);
            this.btnBack.TabIndex = 31;
            this.btnBack.Text = "⌫";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.BtnBackspace_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(399, 351);
            this.Controls.Add(this.txtDisplay);
            this.Controls.Add(this.btnMC);
            this.Controls.Add(this.btnMR);
            this.Controls.Add(this.btnMPlus);
            this.Controls.Add(this.btnMMinus);
            this.Controls.Add(this.btnSqrt);
            this.Controls.Add(this.btnPow);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btnDiv);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.btnPi);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btnMul);
            this.Controls.Add(this.btnPercent);
            this.Controls.Add(this.btnInv);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btnMinus);
            this.Controls.Add(this.btnSquare);
            this.Controls.Add(this.btnNegate);
            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btnDot);
            this.Controls.Add(this.btnEq);
            this.Controls.Add(this.btnPlus);
            this.Controls.Add(this.btnCE);
            this.Controls.Add(this.btnBack);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculadora - VS2022";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
